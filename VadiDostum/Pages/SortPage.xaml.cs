using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class SortPage : MiniGamePage
{
    public SortPage(SortViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
    }

    private void OnBoardAreaSizeChanged(object? sender, EventArgs e) =>
        SceneLayout.Fit(Board, BoardFrame, SceneLayout.BeltBounds, BoardArea.Width, BoardArea.Height);
}
