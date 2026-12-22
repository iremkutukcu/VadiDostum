using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class AlbumPage : ContentPage
{
    private readonly AlbumViewModel _viewModel;

    public AlbumPage(AlbumViewModel viewModel)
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
