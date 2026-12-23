using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class CottagePage : ContentPage
{
    private readonly CottageViewModel _viewModel;

    public CottagePage(CottageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.SayHello();
    }

    private void OnRoomAreaSizeChanged(object? sender, EventArgs e) =>
        SceneLayout.Fit(Room, RoomFrame, SceneLayout.RoomBounds, RoomArea.Width, RoomArea.Height);
}
