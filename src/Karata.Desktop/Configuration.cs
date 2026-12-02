using Karata.Kit.Security;

namespace Karata.Desktop;

// Karata.Desktop is a public client - there is no client secret since it uses the Authorization Code grant.
public static class Configuration
{
#if DEBUG
    public const string Environment = "Development";
#else
    public const string Environment = "Production";
#endif

    public static readonly Dictionary<string, ClientConfiguration> Client = new()
    {
        ["Development"] = new(
            Id: "karata-desktop",
            Authority: "https://localhost:18080/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        ),
        ["Production"] = new(
            Id: "karata-desktop",
            Authority: "https://id.karata.app/realms/karata",
            Audiences: ["karata-cards", "karata-platform", "karata-trivia"]
        )
    };
}