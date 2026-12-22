using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class GamesPage : ContentPage
{
    private readonly GamesViewModel _viewModel;

    public GamesPage(GamesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}
