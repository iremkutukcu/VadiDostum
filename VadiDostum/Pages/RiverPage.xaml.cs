using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class RiverPage : MiniGamePage
{
    public RiverPage(RiverViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }

    private void OnBoardAreaSizeChanged(object? sender, EventArgs e) =>
        SceneLayout.Fit(Board, BoardFrame, SceneLayout.RiverBounds, BoardArea.Width, BoardArea.Height);
}
