using Microsoft.Extensions.Logging;
using VadiDostum.Pages;
using VadiDostum.Services;
using VadiDostum.ViewModels;

namespace VadiDostum;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("VT323-Regular.ttf", "PixelFont");
            });

        // One database and one open game for the whole app.
        builder.Services.AddSingleton<IValleyStore>(_ =>
            new SqliteValleyStore(Path.Combine(FileSystem.AppDataDirectory, "valley.db3")));
        builder.Services.AddSingleton<GameSession>();

        builder.Services.AddTransient<CreateViewModel>();
        builder.Services.AddTransient<ValleyViewModel>();
        builder.Services.AddTransient<GamesViewModel>();
        builder.Services.AddTransient<AlbumViewModel>();
        builder.Services.AddTransient<CharacterViewModel>();
        builder.Services.AddTransient<CottageViewModel>();
        builder.Services.AddTransient<DiaryViewModel>();
        builder.Services.AddTransient<RiverViewModel>();
        builder.Services.AddTransient<MemoryViewModel>();
        builder.Services.AddTransient<SortViewModel>();

        // Transient: every mini game starts with a new page and a new board.
        builder.Services.AddTransient<CreatePage>();
        builder.Services.AddTransient<ValleyPage>();
        builder.Services.AddTransient<GamesPage>();
        builder.Services.AddTransient<AlbumPage>();
        builder.Services.AddTransient<CharacterPage>();
        builder.Services.AddTransient<CottagePage>();
        builder.Services.AddTransient<DiaryPage>();
        builder.Services.AddTransient<RiverPage>();
        builder.Services.AddTransient<MemoryPage>();
        builder.Services.AddTransient<SortPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
