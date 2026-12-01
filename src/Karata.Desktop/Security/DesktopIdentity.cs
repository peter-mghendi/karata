using System.Buffers.Text;
using System.Security.Claims;
using System.Text.Json;
using Duende.IdentityModel.Client;
using Duende.IdentityModel.OidcClient;
using Karata.Kit.Security;
using Karata.Surface.Security;
using Microsoft.Extensions.Logging;

namespace Karata.Desktop.Security;

/// <summary>
/// The signed-in user and their tokens, kept in memory while the app runs. Nothing is stored between launches yet.
/// </summary>
public sealed class DesktopIdentity(ClientConfiguration client, ILogger<DesktopIdentity> logger)
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly SemaphoreSlim _signingIn = new(1, 1);
    private readonly SemaphoreSlim _tokens = new(1, 1);
    private Tokens? _current;

    public ClaimsPrincipal User { get; private set; } = Anonymous;

    /// <summary>Raised whenever the user signs in or out.</summary>
    public event Action? Changed;

    public async Task SignInAsync(Parameters? parameters = null)
    {
        // Ignore a second click while the browser is already open.
        if (!await _signingIn.WaitAsync(0)) return;

        try
        {
            var browser = new LoopbackBrowser();
            var result = await Client(browser).LoginAsync(new LoginRequest { FrontChannelExtraParameters = parameters ?? new Parameters() });
            if (result.IsError)
            {
                logger.LogWarning("Signing in failed: {Error} {Description}", result.Error, result.ErrorDescription);
                return;
            }

            await _tokens.WaitAsync();
            try
            {
                _current = new Tokens(result.AccessToken, result.RefreshToken, result.IdentityToken, result.AccessTokenExpiration);
            }
            finally
            {
                _tokens.Release();
            }

            User = CreateUser(result.User, result.AccessToken);
            Changed?.Invoke();
        }
        finally
        {
            _signingIn.Release();
        }
    }

    public async Task SignOutAsync()
    {
        string? identityToken;
        await _tokens.WaitAsync();
        try
        {
            identityToken = _current?.Identity;
            _current = null;
        }
        finally
        {
            _tokens.Release();
        }

        User = Anonymous;
        Changed?.Invoke();

        // End the Keycloak session too, so the next sign-in can be someone else. Signing out locally doesn't wait on it.
        try
        {
            var browser = new LoopbackBrowser();
            await Client(browser).LogoutAsync(new LogoutRequest { IdTokenHint = identityToken });
        }
        catch (Exception e)
        {
            logger.LogWarning(e, "Ending the Keycloak session failed.");
        }
    }

    /// <summary>The access token for Kit, refreshed if it expires within a minute. Null when signed out.</summary>
    public async Task<string?> GetAccessTokenAsync()
    {
        await _tokens.WaitAsync();
        try
        {
            if (_current is null) return null;
            if (_current.ExpiresAt > DateTimeOffset.UtcNow.AddMinutes(1)) return _current.Access;

            var refreshed = await Client().RefreshTokenAsync(_current.Refresh);
            if (refreshed.IsError)
            {
                logger.LogWarning("Refreshing the access token failed: {Error}", refreshed.Error);
                _current = null;
            }
            else
            {
                _current = _current with
                {
                    Access = refreshed.AccessToken,
                    Refresh = refreshed.RefreshToken ?? _current.Refresh,
                    ExpiresAt = refreshed.AccessTokenExpiration
                };
            }
        }
        finally
        {
            _tokens.Release();
        }

        if (_current is null)
        {
            User = Anonymous;
            Changed?.Invoke();
        }

        return _current?.Access;
    }

    private OidcClient Client(LoopbackBrowser? browser = null) => new(new OidcClientOptions
    {
        Authority = client.Authority,
        ClientId = client.Id,
        Scope = string.Join(' ', ["openid", "profile", .. client.Audiences]),
        RedirectUri = browser?.Address("callback") ?? string.Empty,
        PostLogoutRedirectUri = browser?.Address("signed-out") ?? string.Empty,
        Browser = browser
    });

    // Name the user by preferred_username, as Web does, and add their realm roles from the access token.
    private static ClaimsPrincipal CreateUser(ClaimsPrincipal user, string accessToken)
    {
        var identity = new ClaimsIdentity(user.Claims, "oidc", "preferred_username", ClaimTypes.Role);

        var payload = Base64Url.DecodeFromChars(accessToken.Split('.')[1]);
        using var json = JsonDocument.Parse(payload);
        if (json.RootElement.TryGetProperty("realm_access", out var realmAccess))
            identity.AddRealmRoles(realmAccess);

        return new ClaimsPrincipal(identity);
    }

    private sealed record Tokens(string Access, string Refresh, string Identity, DateTimeOffset ExpiresAt);
}
