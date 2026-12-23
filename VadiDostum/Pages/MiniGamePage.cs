using VadiDostum.Models;
using VadiDostum.ViewModels;

namespace VadiDostum.Pages;

/// <summary>Base page of the three games. It owns the timer, because time belongs to the screen.</summary>
public abstract class MiniGamePage : ContentPage
{
    private readonly MiniGameViewModel _viewModel;
    private IDispatcherTimer? _timer;

    protected MiniGamePage(MiniGameViewModel viewModel)
    {
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _timer ??= CreateTimer();
        _timer.Start();
    }

    protected override void OnDisappearing()
    {
        _timer?.Stop();
        // The back arrow of the Windows title bar closes the page without the buttons of the game.
        if (!_viewModel.IsOver) _viewModel.GiveUpCommand.Execute(null);
        base.OnDisappearing();
    }

    /// <summary>The Android back button leaves the game in the same way as the buttons on the page.</summary>
    protected override bool OnBackButtonPressed()
    {
        if (_viewModel.IsOver) _viewModel.CloseCommand.Execute(null);
        else _viewModel.GiveUpCommand.Execute(null);
        return true;
    }

    private IDispatcherTimer CreateTimer()
    {
        var timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(1000.0 / MiniGame.TicksPerSecond);
        timer.Tick += async (_, _) =>
        {
            await _viewModel.TickAsync();
            if (_viewModel.IsOver) timer.Stop();
        };
        return timer;
    }
}
