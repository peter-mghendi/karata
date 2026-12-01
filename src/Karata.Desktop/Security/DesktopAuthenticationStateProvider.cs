using Microsoft.AspNetCore.Components.Authorization;

namespace Karata.Desktop.Security;

public sealed class DesktopAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly DesktopIdentity _identity;

    public DesktopAuthenticationStateProvider(DesktopIdentity identity)
    {
        _identity = identity;
        _identity.Changed += OnChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(_identity.User));

    private void OnChanged() => NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_identity.User)));

    public void Dispose() => _identity.Changed -= OnChanged;
}
