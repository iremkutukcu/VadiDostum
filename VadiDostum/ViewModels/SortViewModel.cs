using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

public partial class SortViewModel : MiniGameViewModel
{
    public SortViewModel(GameSession session)
        : base(session, level => new SortGame(level), GameKind.Sort)
    {
        ShowStatus();
    }

    private SortGame Belt => (SortGame)Game;

    [ObservableProperty] private string _itemImage = "";
    [ObservableProperty] private string _itemName = "";

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task SortAsync(string bin)
    {
        Belt.Sort(bin);
        return UpdateAsync();
    }

    protected override void ShowBoard()
    {
        ItemImage = Belt.CurrentItem.Image;
        ItemName = Belt.CurrentItem.Name;
    }
}
