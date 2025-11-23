using BlazorWebApp.Services;
using Microsoft.Extensions.Logging;

namespace FirstBlazorWebApp.Mobile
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
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<IWeatherForecastService, WeatherForecastService>(); 
            
            builder.Services.AddHttpClient("heroapi", c =>
            {
                c.BaseAddress = new Uri("https://127.0.0.1:7239/");
            }).ConfigurePrimaryHttpMessageHandler(() =>
                new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });
            builder.Services.AddScoped<IHeroService, HeroService>();
            builder.Services.AddScoped<IPowerService, PowerService>();
            builder.Services.AddScoped<ISchoolService, SchoolService>();
            return builder.Build();
        }
    }
}
