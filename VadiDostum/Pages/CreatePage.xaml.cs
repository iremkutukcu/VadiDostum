using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class CreatePage : ContentPage
{
    private readonly CreateViewModel _viewModel;

    public CreatePage(CreateViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    /// <summary>Runs after this page is open, so it is safe to go to another page from here.</summary>
    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        _viewModel.LoadCommand.Execute(null);
    }
}
