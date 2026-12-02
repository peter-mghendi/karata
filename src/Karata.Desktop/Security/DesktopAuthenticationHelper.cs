using Duende.IdentityModel.Client;
using Karata.Kit.Security;
using Karata.Surface.Security;

namespace Karata.Desktop.Security;

public sealed class DesktopAuthenticationHelper(DesktopIdentity identity, ClientConfiguration client) : AuthenticationHelper
{
    public override Task LoginAsync(string? returnTo = null) => identity.SignInAsync();

    public override Task RegisterAsync(string? returnTo = null) =>
        identity.SignInAsync(new Parameters { { "prompt", "create" } });

    public override Task LogoutAsync(string? returnTo = null) => identity.SignOutAsync();

    public override Task OpenAccountAsync(string? returnTo = null)
    {
        LoopbackBrowser.Open($"{client.Authority.TrimEnd('/')}/account?referrer={client.Id}");
        return Task.CompletedTask;
    }
}
