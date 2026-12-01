using System.Security.Claims;
using System.Text.Json;
using Karata.Surface.Security;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication.Internal;

namespace Karata.Surface.WebAssembly.Security;

public class KeycloakClaimsPrincipalFactory(IAccessTokenProviderAccessor accessor)
    : AccountClaimsPrincipalFactory<RemoteUserAccount>(accessor)
{
    public override async ValueTask<ClaimsPrincipal> CreateUserAsync(
        RemoteUserAccount account,
        RemoteAuthenticationUserOptions options
    )
    {
        var user = await base.CreateUserAsync(account, options);
        if (user.Identity is not { IsAuthenticated: true })
            return user;

        var identity = (ClaimsIdentity)user.Identity;
        if (!account.AdditionalProperties.TryGetValue("realm_access", out var json) || json is not JsonElement element)
            return user;

        identity.AddRealmRoles(element);
        return user;
    }
}