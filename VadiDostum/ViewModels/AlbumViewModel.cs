using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The animals that came to the valley, and the ones still to come.</summary>
public partial class AlbumViewModel : ObservableObject
{
    private readonly GameSession _session;

    public AlbumViewModel(GameSession session)
    {
        _session = session;
    }

    public ObservableCollection<AlbumEntry> Animals { get; } = [];

    [ObservableProperty]
    private string _title = "";

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;

        Title = $"Vadinin sakinleri: {valley.Neighbours.Count} / {Catalog.Animals.Count}";
        Animals.Clear();
        foreach (var animal in Catalog.Animals)
        {
            bool hasCome = valley.Neighbours.Any(n => n.Code == animal.Code);
            Animals.Add(new AlbumEntry(
                hasCome ? animal.Name : "Henüz gelmedi",
                hasCome ? animal.Fact : animal.HowToMeet,
                animal.Image,
                hasCome));
        }
    }
}

public record AlbumEntry(string Title, string Text, string Image, bool HasCome);
