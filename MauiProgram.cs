using Microsoft.Extensions.Logging;
using Funcionesdeldispositivo.Servicios;
using Funcionesdeldispositivo.ViewModels;

namespace Funcionesdeldispositivo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IPersonaDatabaseService, PersonaDatabaseService>();
            builder.Services.AddSingleton<IDeviceFeaturesService, DeviceFeaturesService>();
            builder.Services.AddSingleton<PersonasViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<AppShell>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
