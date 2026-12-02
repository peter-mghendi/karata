using Karata.Kit;
using Karata.Surface;
using Karata.Surface.WebAssembly;
using Karata.Surface.WebAssembly.Security;
using Karata.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddKeyedSingleton(nameof(Hosts.Web), Hosts.Web[builder.HostEnvironment.Environment]);
builder.Services
    .AddKarataOidc(Configuration.Client[builder.HostEnvironment.Environment])
    .AddKarataCards((cards, services) =>
    {
        cards.Host = new Uri(Hosts.Cards[builder.HostEnvironment.Environment].Host);
        cards.TokenProvider = async () => await TokenProvider.ProvideAsync(services);
    })
    .AddKarataPlatform((platform, services) =>
    {
        platform.Host = new Uri(Hosts.Platform[builder.HostEnvironment.Environment].Host);
        platform.TokenProvider = async () => await TokenProvider.ProvideAsync(services);
    })
    .AddKarataTrivia((trivia, services) =>
    {
        trivia.Host = new Uri(Hosts.Trivia[builder.HostEnvironment.Environment].Host);
        trivia.TokenProvider = async () => await TokenProvider.ProvideAsync(services);
    })
    .AddKarataSurface()
    .AddKarataBotInterface(new Uri(Hosts.Bot[builder.HostEnvironment.Environment].Host));

await builder.Build().RunAsync();