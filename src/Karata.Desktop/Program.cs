using System.Runtime.InteropServices;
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
        // WebKitGTK's GPU renderer draws text with grey smoothing and sits it slightly high next to icons.
        if (OperatingSystem.IsLinux()) WebKit.UseCpuRendering();

        var builder = PhotinoBlazorAppBuilder.CreateDefault(args);
        
        var environment = Configuration.Environment;
        var client = Configuration.Client[environment];

        builder.Services.AddLogging();
        builder.RootComponents.Add<App>("#app");
        builder.Services
            .AddAuthorizationCore()
            .AddSingleton(client)
            .AddKeyedSingleton(nameof(Hosts.Web), Hosts.Web[environment])
            .AddSingleton<DesktopIdentity>()
            .AddScoped<AuthenticationStateProvider, DesktopAuthenticationStateProvider>()
            .AddScoped<AuthenticationHelper, DesktopAuthenticationHelper>()
            .AddKarataCards((cards, services) =>
            {
                cards.Host = new Uri(Hosts.Cards[environment].Host);
                cards.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataPlatform((platform, services) =>
            {
                platform.Host = new Uri(Hosts.Platform[environment].Host);
                platform.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataTrivia((trivia, services) =>
            {
                trivia.Host = new Uri(Hosts.Trivia[environment].Host);
                trivia.TokenProvider = () => services.GetRequiredService<DesktopIdentity>().GetAccessTokenAsync();
            })
            .AddKarataSurface()
            .AddKarataBotInterface(new Uri(Hosts.Bot[environment].Host));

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

file static class WebKit
{
    // WebKitGTK's web process inherits the native environment, which Environment.SetEnvironmentVariable doesn't
    // change on Linux. Anyone who sets the variable themselves keeps their value.
    public static void UseCpuRendering() => SetEnv("WEBKIT_SKIA_ENABLE_CPU_RENDERING", "1", overwrite: 0);

    [DllImport("libc", EntryPoint = "setenv")]
    private static extern int SetEnv(string name, string value, int overwrite);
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