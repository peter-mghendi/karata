using Karata.Kit.Security;
using Microsoft.AspNetCore.Components;
using Karata.Surface.Security;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace Karata.Surface.WebAssembly.Security;

file static class Route
{
    public const string Login = "authentication/login";
    public const string Logout = "authentication/logout";
    public const string Root = "/";
}

public sealed class BrowserAuthenticationHelper(ClientConfiguration client, NavigationManager navigator) : AuthenticationHelper
{
    private string CurrentPath => navigator.ToAbsoluteUri(navigator.Uri).GetLeftPart(UriPartial.Path);

    public override Task LoginAsync(string? returnTo = null)
    {
        var options = new InteractiveRequestOptions
        {
            Interaction = InteractionType.SignIn,
            ReturnUrl = returnTo ?? CurrentPath
        };

        navigator.NavigateToLogin(Route.Login, options);
        return Task.CompletedTask;
    }

    public override Task LogoutAsync(string? returnTo = null)
    {
        navigator.NavigateToLogout(Route.Logout, returnTo ?? Route.Root);
        return Task.CompletedTask;
    }

    public override Task RegisterAsync(string? returnTo = null)
    {
        var options = new InteractiveRequestOptions
        {
            Interaction = InteractionType.SignIn,
            ReturnUrl = returnTo ?? CurrentPath
        };

        options.TryAddAdditionalParameter("prompt", "create");
        navigator.NavigateToLogin(Route.Login, options);
        return Task.CompletedTask;
    }

    public override Task OpenAccountAsync(string? returnTo = null)
    {
        var parameters = new Dictionary<string, string>
        {
            { "referrer", client.Id },
            { "referrer_uri", returnTo ?? CurrentPath },
        };

        var builder = new UriBuilder(client.Authority.TrimEnd('/'));
        builder.Path += "/account";
        builder.Query = string.Join('&', parameters.Select(pair => $"{pair.Key}={pair.Value}"));

        navigator.NavigateTo(builder.ToString(), forceLoad: true);
        return Task.CompletedTask;
    }
}
