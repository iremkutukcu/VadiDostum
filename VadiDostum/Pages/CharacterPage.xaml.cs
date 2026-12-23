using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class CharacterPage : ContentPage
{
    private readonly CharacterViewModel _viewModel;

    public CharacterPage(CharacterViewModel viewModel)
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
