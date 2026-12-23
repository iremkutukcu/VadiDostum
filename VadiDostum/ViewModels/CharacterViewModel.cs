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
    [ObservableProperty] private PetLook? _petLook;
    [ObservableProperty] private string _speciesAndStage = "";
    [ObservableProperty] private string _personality = "";
    [ObservableProperty] private string _power = "";
    [ObservableProperty] private string _nature = "";
    [ObservableProperty] private string _traits = "";

    [ObservableProperty] private List<LookChoice> _colors = [];
    [ObservableProperty] private List<LookChoice> _accessories = [];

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
    [ObservableProperty] private string _themeButtonText = "";
    [ObservableProperty] private string _errorMessage = "";

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;
        var pet = valley.Pet;
        var species = Catalog.Species.First(s => s.Code == pet.Species);

        Name = pet.Name;
        PetLook = pet.Look;
        SpeciesAndStage = $"{species.Name}, {pet.StageName}";
        Personality = species.Personality;
        Power = species.Power;
        Nature = pet.Nature;
        Traits = $"Şefkat {pet.Kindness}, cesaret {pet.Bravery}, akıl {pet.Cleverness}";

        Colors = Catalog.Colors.Select((option, i) => new LookChoice(
            option, i, $"{pet.Species}_{option.Code}_baby_happy.png", option.Code == pet.Color)).ToList();
        Accessories = Catalog.Accessories.Select((option, i) => new LookChoice(
            option, i, $"{option.Code}_icon.png", option.Code == pet.Accessory)).ToList();

        Happiness = Happiness with { Value = pet.Happiness };
        Energy = Energy with { Value = pet.Energy };
        Growth = Growth with { Value = pet.Growth };
        GrowthText = pet.Stage == PetStage.Grown
            ? "Büyümesini tamamladı."
            : $"Sonraki aşamaya {pet.PointsToGrow} puan kaldı.";

        EggImage = $"{pet.Species}_{pet.Color}_egg.png";
        BabyImage = $"{pet.Species}_{pet.Color}_baby_happy.png";
        GrownImage = $"{pet.Species}_{pet.Color}_grown_happy.png";
        IsBabyReached = pet.Stage != PetStage.Egg;
        IsGrownReached = pet.Stage == PetStage.Grown;

        ThemeButtonText = App.IsDark ? "Açık temaya geç" : "Koyu temaya geç";
        Day = pet.Day;
        Streak = pet.Streak;
        NeighbourCount = valley.Neighbours.Count;
    }

    [RelayCommand]
    private async Task ChooseColorAsync(LookChoice choice)
    {
        if (_session.Valley is not { } valley) return;
        valley.Pet.Color = choice.Option.Code;
        await ShowAndSaveAsync();
    }

    [RelayCommand]
    private async Task ChooseAccessoryAsync(LookChoice choice)
    {
        if (_session.Valley is not { } valley) return;
        valley.Pet.Accessory = choice.Option.Code;
        await ShowAndSaveAsync();
    }

    private async Task ShowAndSaveAsync()
    {
        Refresh();
        try
        {
            await _session.SaveAsync();
            ErrorMessage = "";
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Görünüm kaydedilemedi. Lütfen tekrar dene.";
        }
    }

    [RelayCommand]
    private void ChangeTheme()
    {
        App.IsDark = !App.IsDark;
        Refresh();
    }

    [RelayCommand]
    private Task OpenDiaryAsync() => Shell.Current.GoToAsync(Routes.Diary);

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

/// <summary>One colour or accessory card on the character page.</summary>
public record LookChoice(LookOption Option, int Column, string Image, bool IsSelected);
