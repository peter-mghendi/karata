using Karata.Kit.Configuration;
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

    public static readonly Dictionary<string, HostConfiguration> Bot = new()
    {
        ["Development"] = new(Host: "https://localhost:7242/api/bots/random"),
        ["Production"] = new(Host: "https://bot.karata.app/api/bots/random")
    };

    public static readonly Dictionary<string, HostConfiguration> Cards = new()
    {
        ["Development"] = new(Host: "https://localhost:7240"),
        ["Production"] = new(Host: "https://cards.karata.app")
    };

    public static readonly Dictionary<string, HostConfiguration> Platform = new()
    {
        ["Development"] = new(Host: "https://localhost:7243"),
        ["Production"] = new(Host: "https://platform.karata.app")
    };

    public static readonly Dictionary<string, HostConfiguration> Trivia = new()
    {
        ["Development"] = new(Host: "https://localhost:7244"),
        ["Production"] = new(Host: "https://trivia.karata.app")
    };

    public static readonly Dictionary<string, HostConfiguration> Web = new()
    {
        ["Development"] = new(Host: "https://localhost:7241"),
        ["Production"] = new(Host: "https://web.karata.app")
    };
}