using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

public partial class SortViewModel : MiniGameViewModel
{
    private const double BeltSpeed = 3;
    private const double BeltStripe = 24;

    public SortViewModel(GameSession session)
        : base(session, level => new SortGame(level), GameKind.Sort)
    {
        ShowStatus();
    }

    private SortGame Belt => (SortGame)Game;

    public ObservableCollection<MovingPicture> Pictures { get; } = [];

    [ObservableProperty] private string _itemName = "";

    /// <summary>How far the stripes of the belt have moved. After one stripe they start again.</summary>
    [ObservableProperty] private double _beltX;

    /// <summary>Place of the arrow above the first item.</summary>
    [ObservableProperty] private double _arrowX;

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task SortAsync(string bin)
    {
        Belt.Sort(bin);
        return UpdateAsync();
    }

    protected override void ShowBoard()
    {
        MovingPicture.Update(Pictures, Belt.Items, SceneLayout.OnBelt);
        ItemName = Belt.CurrentTrash.Name;
        ArrowX = SceneLayout.OnBelt(Belt.Items[0]).X;
        BeltX = (BeltX + BeltSpeed) % BeltStripe;
    }
}
