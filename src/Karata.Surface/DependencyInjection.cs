using Blazored.LocalStorage;
using Howler.Blazor.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using MudExtensions.Services;
using TextCopy;

namespace Karata.Surface;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddKarataSurface()
        {
            services.AddBlazoredLocalStorage();
            services.InjectClipboard();
            services.AddMudServices();
            services.AddMudExtensions();
            services.AddScoped<SurfaceTheme>();
            services.AddScoped<IHowl, Howl>();
            services.AddScoped<IHowlGlobal, HowlGlobal>();

            return services;
        }
    }
}