using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>Main page: the pet, the valley, the daily goals and the events.</summary>
public partial class ValleyViewModel : ObservableObject
{
    private readonly GameSession _session;
    private PlantType? _plantToPlace;

    public ValleyViewModel(GameSession session)
    {
        _session = session;
    }

    public ObservableCollection<SceneItem> SceneItems { get; } = [];
    public ObservableCollection<PlantOffer> PlantOffers { get; } = [];
    public ObservableCollection<EventChoice> EventChoices { get; } = [];

    [ObservableProperty] private string _petName = "";
    [ObservableProperty] private string _stageAndDay = "";
    [ObservableProperty] private PetLook? _petLook;
    [ObservableProperty] private string _background = "valley_dirty.png";
    [ObservableProperty] private string _message = "";
    [ObservableProperty] private string _errorMessage = "";

    [ObservableProperty] private int _seeds;
    [ObservableProperty] private int _streak;
    [ObservableProperty] private Stat _happiness = new("Mutluluk", 0);
    [ObservableProperty] private Stat _energy = new("Enerji", 0);
    [ObservableProperty] private Stat _valleyHealth = new("Vadi sağlığı", 0);
    [ObservableProperty] private Stat _growth = new("Büyüme", 0);

    [ObservableProperty] private string _trashGoalText = "";
    [ObservableProperty] private bool _isTrashGoalDone;
    [ObservableProperty] private bool _isGameGoalDone;
    [ObservableProperty] private bool _isPlantGoalDone;

    [ObservableProperty] private bool _isPlantMenuOpen;
    [ObservableProperty] private bool _isEventOpen;
    [ObservableProperty] private string _eventTitle = "";
    [ObservableProperty] private string _eventText = "";
    [ObservableProperty] private string? _eventImage;
    [ObservableProperty] private string _eventBudget = "";

    // The same panel first shows the choices, then the result.
    [ObservableProperty] private bool _isResultShown;
    [ObservableProperty] private string _resultText = "";
    [ObservableProperty] private string _resultChanges = "";
    [ObservableProperty] private string _resultTrait = "";
    [ObservableProperty] private bool _isStoryOpen;

    /// <summary>Copies the state of the valley to the properties that the page shows.</summary>
    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;
        var pet = valley.Pet;

        PetName = pet.Name;
        StageAndDay = $"{pet.StageName}, {pet.Day}. gün";
        PetLook = pet.Look;
        Background = pet.ValleyHealth < 40 ? "valley_dirty.png"
            : pet.ValleyHealth < 72 ? "valley_recovering.png"
            : "valley_clean.png";
        Message = _session.Message;

        Seeds = pet.Seeds;
        Streak = pet.Streak;
        Happiness = Happiness with { Value = pet.Happiness };
        Energy = Energy with { Value = pet.Energy };
        ValleyHealth = ValleyHealth with { Value = pet.ValleyHealth };
        Growth = Growth with { Value = pet.Growth };

        IsTrashGoalDone = valley.IsTrashGoalDone;
        TrashGoalText = $"{Valley.TrashPerDay - valley.Trash.Count} / {Valley.TrashPerDay}";
        IsGameGoalDone = pet.WonGameToday;
        IsPlantGoalDone = pet.PlantedToday;

        ShowSceneItems(BuildScene(valley));
        ShowEvent(valley);
    }

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task TapItemAsync(SceneItem item) => item.Kind switch
    {
        SceneItemKind.Trash => DoAsync(valley => valley.CollectTrash(item.Number)),
        SceneItemKind.Plant => DoAsync(valley => valley.WaterPlant(item.Number)),
        SceneItemKind.EmptyPlot => PlacePlantAsync(item.Number),
        SceneItemKind.Animal => DoAsync(valley => valley.TalkTo(Catalog.Animals[item.Number].Code)),
        _ => Task.CompletedTask
    };

    [RelayCommand(AllowConcurrentExecutions = true)]
    private Task HugAsync() => DoAsync(valley => valley.Hug());

    [RelayCommand]
    private Task OpenCottageAsync() => Shell.Current.GoToAsync(Routes.Cottage);

    [RelayCommand]
    private Task FeedAsync() => DoAsync(valley => valley.Feed());

    [RelayCommand]
    private void TogglePlantMenu()
    {
        if (_session.Valley is not { } valley) return;

        _plantToPlace = null;
        IsPlantMenuOpen = !IsPlantMenuOpen;
        if (IsPlantMenuOpen)
        {
            PlantOffers.Clear();
            foreach (var plant in Catalog.Plants)
                PlantOffers.Add(new PlantOffer(plant, $"{valley.PriceOf(plant)} tohum"));
        }
        Refresh();
    }

    [RelayCommand]
    private void ChoosePlant(PlantOffer offer)
    {
        if (_session.Valley is not { } valley) return;

        IsPlantMenuOpen = false;
        if (valley.Plants.Count == Valley.PlotCount)
            _session.Message = "Boş toprak kalmadı. Bitkilere dokunup onları sulayabilirsin.";
        else if (valley.Pet.Seeds < valley.PriceOf(offer.Plant))
            _session.Message = $"Bunun için {offer.PriceText} gerekiyor. Oyun oynayıp kazanabiliriz.";
        else
        {
            _plantToPlace = offer.Plant;
            _session.Message = "Dikmek için boş bir toprağa dokun.";
        }
        Refresh();
    }

    private Task PlacePlantAsync(int plot)
    {
        if (_plantToPlace is not { } plant) return Task.CompletedTask;
        _plantToPlace = null;
        return DoAsync(valley => valley.AddPlant(plot, plant));
    }

    [RelayCommand]
    private async Task EndDayAsync()
    {
        if (_session.Valley is not { } valley) return;

        if (valley.Pet.Streak > 0 && !valley.AreAllGoalsDone)
        {
            bool isSure = await Shell.Current.DisplayAlertAsync(
                "Hedefler bitmedi", "Günü şimdi bitirirsen zincirin sıfırlanır.", "Günü bitir", "Vazgeç");
            if (!isSure) return;
        }
        await DoAsync(v => v.EndDay());
    }

    [RelayCommand]
    private Task ChooseOptionAsync(EventChoice choice) => DoAsync(valley =>
    {
        if (valley.ChooseOption(choice.Option) is not { } outcome) return "Bunu şimdi yapamayız.";

        IsResultShown = true;
        ResultText = outcome.Text;
        ResultChanges = outcome.Changes;
        IsStoryOpen = outcome.Later is not null;
        ResultTrait = choice.Option.Trait switch
        {
            Trait.Kind => "Şefkat +1",
            Trait.Brave => "Cesaret +1",
            _ => "Akıl +1"
        };

        // The decision may also have brought news, for example a new neighbour.
        var lastLine = valley.Diary[^1];
        return lastLine.EventCode == "" ? lastLine.Text : "Bunu günlüğüme yazdım!";
    });

    [RelayCommand]
    private void CloseResult()
    {
        IsResultShown = false;
        Refresh();
    }

    /// <summary>Every action works the same way: change the valley, show it, save it.</summary>
    private async Task DoAsync(Func<Valley, string> action)
    {
        if (_session.Valley is not { } valley) return;

        IsPlantMenuOpen = false;
        _plantToPlace = null;
        _session.Message = action(valley);
        Refresh();

        try
        {
            await _session.SaveAsync();
            ErrorMessage = "";
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Oyun kaydedilemedi. Diskte yer olduğundan emin ol, sonraki hamlede yeniden denenecek.";
        }
    }

    private List<SceneItem> BuildScene(Valley valley)
    {
        var items = new List<SceneItem>();

        foreach (var neighbour in valley.Neighbours)
        {
            var animal = Catalog.Animal(neighbour.Code);
            items.Add(new(SceneItemKind.Animal, Catalog.Animals.IndexOf(animal), animal.Image,
                $"{animal.Nickname}, konuşmak için dokun", SceneLayout.Animal(animal.Code)));
            if (neighbour.Request >= 0)
                items.Add(new(SceneItemKind.Animal, Catalog.Animals.IndexOf(animal),
                    neighbour.IsRequestDone ? "mark_heart.png" : "mark_request.png",
                    $"{animal.Nickname} seni çağırıyor", SceneLayout.Mark(animal.Code)));
        }

        foreach (var plant in valley.Plants)
        {
            var type = Catalog.Plant(plant.Code);
            bool isSeedling = plant.AgeInDays == 0;
            items.Add(new(SceneItemKind.Plant, plant.Plot,
                isSeedling ? "plant_fide.png" : type.Image,
                $"{type.Name}, sulamak için dokun",
                isSeedling ? SceneLayout.Seedling(plant.Plot) : SceneLayout.Plant(plant.Plot, type.Size)));
        }

        foreach (var piece in valley.Trash)
        {
            var type = Catalog.TrashOf(piece.Code);
            items.Add(new(SceneItemKind.Trash, piece.Spot, type.Image, $"{type.Name}, toplamak için dokun",
                SceneLayout.Trash(piece.Spot)));
        }

        if (_plantToPlace is not null)
        {
            for (int plot = 0; plot < Valley.PlotCount; plot++)
                if (valley.Plants.All(p => p.Plot != plot))
                    items.Add(new(SceneItemKind.EmptyPlot, plot, "plot.png", $"Boş toprak {plot + 1}",
                        SceneLayout.EmptyPlot(plot)));
        }
        return items;
    }

    /// <summary>Changes only the pictures that are different, so the others do not blink.</summary>
    private void ShowSceneItems(List<SceneItem> items)
    {
        foreach (var old in SceneItems.Where(i => !items.Contains(i)).ToList())
            SceneItems.Remove(old);

        for (int i = 0; i < items.Count; i++)
            if (i >= SceneItems.Count || SceneItems[i] != items[i])
                SceneItems.Insert(i, items[i]);
    }

    /// <summary>The player sees the price and the risk, but not what will happen.</summary>
    private static string HintFor(Valley valley, EventOption option) => option.Risk == 0
        ? option.PriceText
        : $"{option.PriceText}, risk %{valley.RiskOf(option)}";

    private void ShowEvent(Valley valley)
    {
        IsEventOpen = IsResultShown || valley.CurrentEvent is not null;
        if (IsResultShown) return;

        EventChoices.Clear();
        if (valley.CurrentEvent is not { } current) return;

        EventTitle = current.Title;
        EventText = current.Text;
        EventImage = current.Image;
        EventBudget = $"Kesende {valley.Pet.Seeds} tohum, sende {valley.Pet.Energy} enerji var";
        foreach (var option in current.Options)
            EventChoices.Add(new EventChoice(option, HintFor(valley, option), valley.CanChoose(option)));
    }
}

/// <summary>One bar at the top of the page. The bar needs a ratio from 0 to 1.</summary>
public record Stat(string Name, int Value)
{
    public double Ratio => Math.Max(0.01, Value / (double)Pet.MaxStat);
}

public record PlantOffer(PlantType Plant, string PriceText);

public record EventChoice(EventOption Option, string Hint, bool IsPossible);
