using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>First page: opens the saved game, or lets the player choose an egg.</summary>
public partial class CreateViewModel : ObservableObject
{
    private readonly GameSession _session;

    public CreateViewModel(GameSession session)
    {
        _session = session;
        Eggs = Catalog.Species.Select((species, i) => new EggChoice(species, i)).ToList();
        SelectEgg(Eggs[1]);
    }

    public List<EggChoice> Eggs { get; }

    [ObservableProperty]
    private EggChoice? _selectedEgg;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    private string _name = "";

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isFormVisible;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private bool _canRetry;

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        IsFormVisible = false;
        CanRetry = false;
        ErrorMessage = "";
        try
        {
            if (await _session.LoadAsync())
                await Shell.Current.GoToAsync(Routes.Valley, animate: false);
            else
                IsFormVisible = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Kayıtlı oyun açılamadı. Lütfen tekrar dene.";
            CanRetry = true;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SelectEgg(EggChoice egg)
    {
        foreach (var choice in Eggs) choice.IsSelected = choice == egg;
        SelectedEgg = egg;
    }

    private bool CanStart => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        if (SelectedEgg is null) return;
        ErrorMessage = "";
        try
        {
            await _session.StartNewAsync(Name.Trim(), SelectedEgg.Species.Code);
            Name = "";
            await Shell.Current.GoToAsync(Routes.Valley);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "Oyun kaydedilemedi. Lütfen tekrar dene.";
        }
    }
}

/// <summary>One egg card on the first page.</summary>
public partial class EggChoice : ObservableObject
{
    public EggChoice(PetSpecies species, int column)
    {
        Species = species;
        Column = column;
    }

    public PetSpecies Species { get; }
    public int Column { get; }
    public string EggImage => $"{Species.Code}_{Pet.NaturalColor}_egg.png";
    public string BabyImage => $"{Species.Code}_{Pet.NaturalColor}_baby_happy.png";

    [ObservableProperty]
    private bool _isSelected;
}
