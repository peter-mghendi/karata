using System.Security.Claims;
using Karata.Kit.Security;
using Karata.Surface.Security;
using Karata.Surface.WebAssembly.Security;
using Microsoft.Extensions.DependencyInjection;

namespace Karata.Surface.WebAssembly;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddKarataOidc(ClientConfiguration client)
        {
            services.AddSingleton(client);
            services.AddOidcAuthentication(options =>
            {
                options.ProviderOptions.Authority = client.Authority;
                options.ProviderOptions.ClientId = client.Id;
                options.ProviderOptions.MetadataUrl = $"{client.Authority}/.well-known/openid-configuration";
                options.ProviderOptions.ResponseType = "code";

                foreach (var audience in client.Audiences)
                {
                    options.ProviderOptions.DefaultScopes.Add(audience);
                }

                options.UserOptions.NameClaim = "preferred_username";
                options.UserOptions.RoleClaim = ClaimTypes.Role;
                options.UserOptions.ScopeClaim = "scope";
            })
            .AddAccountClaimsPrincipalFactory<KeycloakClaimsPrincipalFactory>();

            services.AddScoped<AuthenticationHelper, BrowserAuthenticationHelper>();

            return services;
        }
    }
}
