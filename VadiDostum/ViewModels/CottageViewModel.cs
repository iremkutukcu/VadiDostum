using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.ViewModels;

/// <summary>The cottage: brew tea from the plants of the valley and buy furniture with seeds.</summary>
public partial class CottageViewModel : ObservableObject
{
    private readonly GameSession _session;

    public CottageViewModel(GameSession session)
    {
        _session = session;
        Recipes = Catalog.Teas.Select((tea, i) => new RecipeCard(
            i / 2, i % 2, tea.Name,
            $"Mutluluk +{tea.Happiness} enerji +{tea.Energy}",
            tea.Ingredients.Select(code => Catalog.Plant(code).IngredientImage).ToList())).ToList();
    }

    public List<RecipeCard> Recipes { get; }

    /// <summary>The plants that the player has put in the teapot.</summary>
    public ObservableCollection<PlantType> Pot { get; } = [];

    [ObservableProperty] private PetLook? _petLook;
    [ObservableProperty] private string _message = "";
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private int _seeds;
    [ObservableProperty] private string _teaText = "";
    [ObservableProperty] private bool _isShopOpen;

    [ObservableProperty] private List<RoomItem> _roomItems = [];
    [ObservableProperty] private List<IngredientCard> _ingredients = [];
    [ObservableProperty] private List<FurnitureOffer> _offers = [];

    public void Refresh()
    {
        if (_session.Valley is not { } valley) return;

        PetLook = valley.Pet.Look;
        Message = _session.Message;
        Seeds = valley.Pet.Seeds;
        TeaText = $"Bugün {valley.Pet.TeasToday} / {Valley.TeasPerDay} fincan";

        // Catalog order decides what stands in front.
        RoomItems = Catalog.Furniture.Where(f => valley.HasFurniture(f.Code))
            .Select(f => new RoomItem(f.Image, f.Name, SceneLayout.FurnitureOf(f.Code))).ToList();

        Ingredients = Catalog.Plants.Select((plant, i) => new IngredientCard(
            plant, i, valley.CountInBasket(plant.Code) - Pot.Count(p => p == plant))).ToList();

        Offers = Catalog.Furniture.Select((f, i) => new FurnitureOffer(
            f, i / 3, i % 3, valley.HasFurniture(f.Code) ? "Odanda" : $"{f.Price} tohum", !valley.HasFurniture(f.Code))).ToList();
    }

    public void SayHello()
    {
        _session.Message = "Kulübemize hoş geldin! Çay mı içsek?";
        Refresh();
    }

    [RelayCommand]
    private void ShowTea() => IsShopOpen = false;

    [RelayCommand]
    private void ShowShop() => IsShopOpen = true;

    [RelayCommand]
    private void AddToPot(IngredientCard card)
    {
        if (card.Left <= 0)
            _session.Message = $"{card.Plant.Ingredient} kalmadı. Vadide {card.Plant.Name.ToLower(Turkish)} varsa her sabah bir tane gelir.";
        else if (Pot.Count == Valley.MaxInPot)
            _session.Message = "Demlik doldu.";
        else
        {
            Pot.Add(card.Plant);
            _session.Message = $"{card.Plant.Ingredient} demliğe girdi.";
        }
        Refresh();
    }

    [RelayCommand]
    private void EmptyPot()
    {
        Pot.Clear();
        _session.Message = "Demliği boşalttık, malzemeler sepette.";
        Refresh();
    }

    [RelayCommand]
    private async Task BrewAsync()
    {
        if (_session.Valley is not { } valley) return;

        int teasBefore = valley.Pet.TeasToday;
        _session.Message = valley.BrewTea(Pot.Select(p => p.Code).ToList());
        if (valley.Pet.TeasToday > teasBefore) Pot.Clear();
        await ShowAndSaveAsync();
    }

    [RelayCommand]
    private async Task BuyAsync(FurnitureOffer offer)
    {
        if (_session.Valley is not { } valley) return;

        _session.Message = valley.BuyFurniture(offer.Type);
        await ShowAndSaveAsync();
    }

    [RelayCommand]
    private Task CloseAsync() => Shell.Current.GoToAsync("..");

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
            ErrorMessage = "Oyun kaydedilemedi, sonraki hamlede yeniden denenecek.";
        }
    }

    private static readonly System.Globalization.CultureInfo Turkish = new("tr-TR");
}

public record RecipeCard(int Row, int Column, string Name, string Effect, List<string> Images);

/// <summary>Left is what the basket still has, without the ones in the teapot.</summary>
public record IngredientCard(PlantType Plant, int Column, int Left);

public record FurnitureOffer(FurnitureType Type, int Row, int Column, string PriceText, bool CanBuy);

public record RoomItem(string Image, string Name, Rect Bounds);
