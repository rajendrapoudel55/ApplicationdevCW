using Microsoft.Extensions.Logging;
using coursework.Data;

namespace coursework;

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

        // 🔹 REGISTER SQLITE DATABASE (IMPORTANT)
        builder.Services.AddSingleton<AppDatabase>(s =>
        {
            var dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "journal.db3"
            );
            return new AppDatabase(dbPath);
        });

        // 🔹 ADD BLAZOR WEBVIEW
        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
