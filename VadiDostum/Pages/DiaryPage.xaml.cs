using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class DiaryPage : ContentPage
{
    private readonly DiaryViewModel _viewModel;

    public DiaryPage(DiaryViewModel viewModel)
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
