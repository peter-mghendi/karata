using Karata.Kit.Security;

namespace Karata.Operations;

// Karata.Operations is a public client - there is no client secret since it uses the Authorization Code grant.
public static class Configuration
{
    public static readonly Dictionary<string, ClientConfiguration> Client = new()
    {
        ["Development"] = new(
            Id: "karata-operations",
            Authority: "https://localhost:18080/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        ),
        ["Production"] = new(
            Id: "karata-operations",
            Authority: "https://id.karata.app/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        )
    };
}