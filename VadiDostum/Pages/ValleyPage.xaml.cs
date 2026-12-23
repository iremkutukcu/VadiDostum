using System.ComponentModel;
using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

public partial class ValleyPage : ContentPage
{
    private const string BreatheAnimation = "Breathe";

    private readonly ValleyViewModel _viewModel;

    public ValleyPage(ValleyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
        _viewModel.PropertyChanged += OnViewModelChanged;

        // The pet grows and shrinks a little, again and again.
        var breathe = new Animation
        {
            { 0, 0.5, new Animation(value => PetPicture.ScaleY = value, 1, 1.04) },
            { 0.5, 1, new Animation(value => PetPicture.ScaleY = value, 1.04, 1) }
        };
        breathe.Commit(this, BreatheAnimation, length: 2400, repeat: () => true);
    }

    protected override void OnDisappearing()
    {
        _viewModel.PropertyChanged -= OnViewModelChanged;
        this.AbortAnimation(BreatheAnimation);
        base.OnDisappearing();
    }

    private void OnSceneAreaSizeChanged(object? sender, EventArgs e) =>
        SceneLayout.Fit(Scene, SceneFrame, SceneLayout.ValleyBounds, SceneArea.Width, SceneArea.Height);

    /// <summary>The pet jumps every time it says something new.</summary>
    private async void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ValleyViewModel.Message)) return;

        await PetPicture.TranslateToAsync(0, -22, 130, Easing.CubicOut);
        await PetPicture.TranslateToAsync(0, 0, 220, Easing.BounceOut);
    }
}
