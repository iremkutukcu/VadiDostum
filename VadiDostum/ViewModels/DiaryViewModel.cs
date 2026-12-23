using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The life of the pet, line by line. The newest line is at the top.</summary>
public partial class DiaryViewModel : ObservableObject
{
    private readonly GameSession _session;

    public DiaryViewModel(GameSession session)
    {
        _session = session;
    }

    [ObservableProperty] private string _title = "";
    [ObservableProperty] private List<DiaryEntry> _entries = [];

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;

        Title = $"{valley.Pet.Name}: yaşam günlüğü";
        Entries = valley.Diary.OrderByDescending(entry => entry.Number).ToList();
    }

    [RelayCommand]
    private Task CloseAsync() => Shell.Current.GoToAsync("..");
}
