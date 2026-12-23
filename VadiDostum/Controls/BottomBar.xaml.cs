namespace VadiDostum.Controls;

public partial class BottomBar : ContentView
{
    private string _current = Routes.Valley;

    public BottomBar()
    {
        InitializeComponent();
    }

    /// <summary>The page that this bar is on. Its tab gets a line.</summary>
    public string Current
    {
        get => _current;
        set
        {
            _current = value;
            var line = value switch
            {
                Routes.Games => GamesTabLine,
                Routes.Album => AlbumTabLine,
                Routes.Character => CharacterTabLine,
                _ => ValleyTabLine
            };
            line.IsVisible = true;
        }
    }

    private async void OnValleyTapped(object? sender, TappedEventArgs e) => await OpenAsync(Routes.Valley);

    private async void OnGamesTapped(object? sender, TappedEventArgs e) => await OpenAsync(Routes.Games);

    private async void OnAlbumTapped(object? sender, TappedEventArgs e) => await OpenAsync(Routes.Album);

    private async void OnCharacterTapped(object? sender, TappedEventArgs e) => await OpenAsync(Routes.Character);

    private async Task OpenAsync(string route)
    {
        if (route != Current) await Shell.Current.GoToAsync(route, animate: false);
    }
}
