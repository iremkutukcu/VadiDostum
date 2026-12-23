using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>The cottage: brewing tea and buying furniture.</summary>
public partial class Valley
{
    public const int TeasPerDay = 2;
    public const int MaxInPot = 3;
    public const int BasketLimit = 9;
    public const int HappinessPerFurniture = 2;

    public int CountInBasket(string plantCode) =>
        Basket.FirstOrDefault(b => b.PlantCode == plantCode)?.Count ?? 0;

    /// <summary>Every plant gives one ingredient each morning.</summary>
    private void AddToBasket(string plantCode)
    {
        var item = Basket.FirstOrDefault(b => b.PlantCode == plantCode);
        if (item is null)
        {
            item = new BasketItem { PlantCode = plantCode };
            Basket.Add(item);
        }
        item.Count = Math.Min(BasketLimit, item.Count + 1);
    }

    /// <summary>Finds the tea made of exactly these ingredients. The order is not important.</summary>
    public static TeaRecipe? FindTea(IEnumerable<string> pot)
    {
        var sorted = pot.Order().ToList();
        return Catalog.Teas.FirstOrDefault(tea => tea.Ingredients.Order().SequenceEqual(sorted));
    }

    /// <summary>Brews the ingredients in the pot. A wrong mix does not use anything up.</summary>
    public string BrewTea(IReadOnlyCollection<string> pot)
    {
        if (FindTea(pot) is not { } tea) return "Bu karışım tarif defterinde yok. Tariflere bir bak.";
        if (Pet.TeasToday >= TeasPerDay) return "Bugünlük iki fincan yeter. Yarın yine demleriz!";
        if (pot.GroupBy(code => code).Any(g => g.Count() > CountInBasket(g.Key))) return "Sepette yeterli malzeme yok.";

        foreach (var code in pot) Basket.First(b => b.PlantCode == code).Count--;
        Pet.TeasToday++;
        CompleteRequests(RequestKind.Tea, tea.Code);

        return Change($"{tea.Name} mis gibi oldu!", experience: 6, energy: tea.Energy,
            happiness: tea.Happiness + Furniture.Count * HappinessPerFurniture);
    }

    public bool HasFurniture(string code) => Furniture.Any(f => f.Code == code);

    public string BuyFurniture(FurnitureType type)
    {
        if (HasFurniture(type.Code)) return $"{type.Name} zaten odamızda.";
        if (Pet.Seeds < type.Price) return $"{type.Name} için {type.Price} tohum gerekiyor.";

        Furniture.Add(new OwnedFurniture { Code = type.Code });
        return Change($"{type.Name} odaya çok yakıştı!", seeds: -type.Price, happiness: 5);
    }
}
