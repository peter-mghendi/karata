using Karata.Kit.Security;

namespace Karata.Web;

// Karata.Web is a public client - there is no client secret since it uses the Authorization Code grant.
public static class Configuration
{
    public static readonly Dictionary<string, ClientConfiguration> Client = new()
    {
        ["Development"] = new(
            Id: "karata-web",
            Authority: "https://localhost:18080/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        ),
        ["Production"] = new(
            Id: "karata-web",
            Authority: "https://id.karata.app/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        )
    };
}