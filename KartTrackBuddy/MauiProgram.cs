using KartTrackBuddy.Services;
using KartTrackBuddy.ViewModels;
using KartTrackBuddy.Views;
using Microcharts.Maui;
using Microsoft.Extensions.Logging;

namespace KartTrackBuddy;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMicrocharts()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("Orbitron-Regular.ttf", "OrbitronRegular");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<IDataStore, JsonDataStore>();
        builder.Services.AddTransient<ICsvExportService, CsvExportService>();

        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<AddLapTimeViewModel>();
        builder.Services.AddTransient<SuccessViewModel>();
        builder.Services.AddTransient<MyTimesViewModel>();
        builder.Services.AddTransient<StatisticsViewModel>();

        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<AddLapTimePage>();
        builder.Services.AddTransient<SuccessPage>();
        builder.Services.AddTransient<MyTimesPage>();
        builder.Services.AddTransient<StatisticsPage>();
        builder.Services.AddTransient<InfoPage>();
        builder.Services.AddTransient<FaqPage>();

        return builder.Build();
    }
}
