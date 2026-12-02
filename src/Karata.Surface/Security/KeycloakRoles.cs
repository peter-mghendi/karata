using System.Security.Claims;
using System.Text.Json;

namespace Karata.Surface.Security;

public static class KeycloakRoles
{
    extension(ClaimsIdentity identity)
    {
        public void AddRealmRoles(JsonElement realmAccess)
        {
            if (!realmAccess.TryGetProperty("roles", out var roles) ||
                roles.ValueKind is not JsonValueKind.Array) return;

            var claims = from role in roles.EnumerateArray()
                let value = role.GetString()
                where value is [_, ..] && !identity.HasClaim(identity.RoleClaimType, value)
                select new Claim(identity.RoleClaimType, value);

            identity.AddClaims(claims);
        }
    }
}
