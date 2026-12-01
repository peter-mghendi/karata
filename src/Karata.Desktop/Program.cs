using Karata.Desktop.Security;
using Karata.Kit;
using Karata.Surface;
using Karata.Surface.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Photino.Blazor;
using Photino.NET;

namespace Karata.Desktop;

class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var builder = PhotinoBlazorAppBuilder.CreateDefault(args);
        
        var environment = Configuration.Environment;
        var client = Configuration.Client[environment];

        builder.Services.AddLogging();
        builder.RootComponents.Add<App>("#app");
        builder.Services
            .AddAuthorizationCore()
            .AddSingleton(client)
            .AddKeyedSingleton(nameof(Configuration.Web), Configuration.Web[environment])
            .AddSingleton<DesktopIdentity>()
            .AddScoped<AuthenticationStateProvider, DesktopAuthenticationStateProvider>()
            .AddScoped<AuthenticationHelper, DesktopAuthenticationHelper>()
            .AddKarataCards((cards, services) =>
            {
                cards.Host = new Uri(Configuration.Cards[environment].Host);
                cards.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataPlatform((platform, services) =>
            {
                platform.Host = new Uri(Configuration.Platform[environment].Host);
                platform.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataTrivia((trivia, services) =>
            {
                trivia.Host = new Uri(Configuration.Trivia[environment].Host);
                trivia.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataSurface()
            .AddKarataBotInterface(new Uri(Configuration.Bot[environment].Host));

        var app = builder.Build();
        app.MainWindow
            // TODO: [Desktop] Use icon without compressed PNG layers for compatibility
            // .SetIconFile("favicon.ico")
            .SetTitle("Karata Desktop");

        AppDomain.CurrentDomain.UnhandledException += (sender, error) =>
        {
            app.MainWindow.ShowMessage("Fatal exception", error.ExceptionObject.ToString());
        };

        Task.Run(() => app.MainWindow.ShowDisclaimer());
        app.Run();
    }
}

file static class Disclaimer
{
    extension(PhotinoWindow window)
    {
        public void ShowDisclaimer()
        {
            window.ShowMessage(
                "Welcome to Karata Desktop!",
                "This application is still under development, and, as such, may lack some features."
            );
        }
    }
}