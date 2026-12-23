using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>Everything about the pet on one page: who it is, how it feels and how it grows.</summary>
public partial class CharacterViewModel : ObservableObject
{
    private readonly GameSession _session;

    public CharacterViewModel(GameSession session)
    {
        _session = session;
    }

    [ObservableProperty] private string _name = "";
    [ObservableProperty] private string? _petImage;
    [ObservableProperty] private string _speciesAndStage = "";
    [ObservableProperty] private string _personality = "";
    [ObservableProperty] private string _power = "";

    [ObservableProperty] private Stat _happiness = new("Mutluluk", 0);
    [ObservableProperty] private Stat _energy = new("Enerji", 0);
    [ObservableProperty] private Stat _growth = new("Büyüme", 0);
    [ObservableProperty] private string _growthText = "";

    [ObservableProperty] private string? _eggImage;
    [ObservableProperty] private string? _babyImage;
    [ObservableProperty] private string? _grownImage;
    [ObservableProperty] private bool _isBabyReached;
    [ObservableProperty] private bool _isGrownReached;

    [ObservableProperty] private int _day;
    [ObservableProperty] private int _streak;
    [ObservableProperty] private int _neighbourCount;
    [ObservableProperty] private string _errorMessage = "";

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;
        var pet = valley.Pet;
        var species = Catalog.Species.First(s => s.Code == pet.Species);

        Name = pet.Name;
        PetImage = pet.Image;
        SpeciesAndStage = $"{species.Name}, {pet.StageName}";
        Personality = species.Personality;
        Power = species.Power;

        Happiness = Happiness with { Value = pet.Happiness };
        Energy = Energy with { Value = pet.Energy };
        Growth = Growth with { Value = pet.Growth };
        GrowthText = pet.Stage == PetStage.Grown
            ? "Büyümesini tamamladı."
            : $"Sonraki aşamaya {pet.PointsToGrow} puan kaldı.";

        EggImage = $"{pet.Species}_egg.png";
        BabyImage = $"{pet.Species}_baby_happy.png";
        GrownImage = $"{pet.Species}_grown_happy.png";
        IsBabyReached = pet.Stage != PetStage.Egg;
        IsGrownReached = pet.Stage == PetStage.Grown;

        Day = pet.Day;
        Streak = pet.Streak;
        NeighbourCount = valley.Neighbours.Count;
    }

    [RelayCommand]
    private async Task RestartAsync()
    {
        bool isSure = await Shell.Current.DisplayAlertAsync(
            "Baştan başla", "Karakterin ve vadin silinecek. Bu geri alınamaz.", "Sil ve başla", "Vazgeç");
        if (!isSure) return;

        try
        {
            await _session.DeleteAsync();
            ErrorMessage = "";
            await Shell.Current.GoToAsync(Routes.Create);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Oyun silinemedi. Lütfen tekrar dene.";
        }
    }
}
