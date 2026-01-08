using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

using JournalApp_One.Services;

namespace JournalApp_One;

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

        // Blazor Hybrid (only keep this if your project is MAUI Blazor)
        builder.Services.AddMauiBlazorWebView();

        // Register your copied services (these class names MUST exist in JournalApp_One.Services)
        builder.Services.AddSingleton<UserService>();
        builder.Services.AddSingleton<AuthenticationService>();
        builder.Services.AddSingleton<MoodCategoryService>();
        builder.Services.AddSingleton<MoodService>();
        builder.Services.AddSingleton<TagService>();
        builder.Services.AddSingleton<JournalService>();
        builder.Services.AddSingleton<JournalMoodService>();
        builder.Services.AddSingleton<JournalTagService>();
        builder.Services.AddSingleton<ThemeService>();
     


#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}