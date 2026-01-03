using Microsoft.Extensions.Logging;
using gorselodev3.Services;
using gorselodev3.Views;

namespace gorselodev3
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Services
            builder.Services.AddSingleton<FirebaseService>();
            builder.Services.AddSingleton<CurrencyService>();
            builder.Services.AddSingleton<NewsService>();
            builder.Services.AddSingleton<WeatherService>();

            // Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<CurrencyPage>();
            builder.Services.AddTransient<NewsPage>();
            builder.Services.AddTransient<WeatherPage>();
            builder.Services.AddTransient<TodoPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<NewsDetailPage>();
            builder.Services.AddTransient<TodoDetailPage>();

            return builder.Build();
        }
    }
}
