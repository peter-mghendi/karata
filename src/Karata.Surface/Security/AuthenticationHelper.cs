namespace Karata.Surface.Security;

/// <summary>
/// Signing in, registering, signing out, and opening the account page. Each app supplies its own:
/// Web and Operations through the browser (<see cref="WebAssembly.Security.BrowserAuthenticationHelper"/>), Desktop through the system browser.
/// </summary>
public abstract class AuthenticationHelper
{
    /// <param name="returnTo">Where to come back to, for apps that navigate away to sign in.</param>
    public abstract Task LoginAsync(string? returnTo = null);

    public abstract Task RegisterAsync(string? returnTo = null);

    public abstract Task LogoutAsync(string? returnTo = null);

    /// <summary>Opens Keycloak's account page, where users edit their profile.</summary>
    public abstract Task OpenAccountAsync(string? returnTo = null);
}
