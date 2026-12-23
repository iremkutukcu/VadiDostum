using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

public partial class RiverViewModel : MiniGameViewModel
{
    private const double WaterSpeed = 4;

    public RiverViewModel(GameSession session)
        : base(session, level => new RiverGame(level), GameKind.River)
    {
        ShowStatus();
    }

    private RiverGame River => (RiverGame)Game;

    public ObservableCollection<MovingPicture> Pictures { get; } = [];

    /// <summary>How far the water picture has moved down.</summary>
    [ObservableProperty] private double _waterY;

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task TapAsync(MovingPicture picture)
    {
        River.Tap(picture.Item);
        return UpdateAsync();
    }

    protected override void ShowBoard()
    {
        MovingPicture.Update(Pictures, River.Items, SceneLayout.InRiver);

        // The water picture is two boards high and both halves are the same, so it can start again unseen.
        WaterY = (WaterY + WaterSpeed) % SceneLayout.RiverBounds.Height;
    }
}
