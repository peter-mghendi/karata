using Karata.Kit.Configuration;

namespace Karata.Surface;

/// <summary>Where the Karata services and Web live, by environment. Each app registers the ones it uses.</summary>
public static class Hosts
{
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
