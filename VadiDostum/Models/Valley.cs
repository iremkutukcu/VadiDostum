using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>
/// The rules of the game. This class knows nothing about screens or the database,
/// so the tests can use it directly. Every action returns the sentence the pet says.
/// The class is in three files: this one, Valley.Cottage.cs and Valley.Neighbours.cs.
/// </summary>
public partial class Valley
{
    public const int PlotCount = 6;
    public const int TrashSpotCount = 8;
    public const int TrashPerDay = 5;
    public const int GameEnergy = 20;
    public const int MealPrice = 2;
    public const int MealsPerDay = 2;
    public const int HugsPerDay = 3;
    public const int WateringEnergy = 5;
    public const int StreakReward = 5;

    private readonly Random _random;

    public Pet Pet { get; }
    public List<Plant> Plants { get; }
    public List<TrashPiece> Trash { get; }
    public List<Neighbour> Neighbours { get; }
    public List<BasketItem> Basket { get; }
    public List<OwnedFurniture> Furniture { get; }

    public Valley(Pet pet, List<Plant> plants, List<TrashPiece> trash, List<Neighbour> neighbours,
        List<BasketItem> basket, List<OwnedFurniture> furniture, Random? random = null)
    {
        Pet = pet;
        Plants = plants;
        Trash = trash;
        Neighbours = neighbours;
        Basket = basket;
        Furniture = furniture;
        _random = random ?? new Random();
    }

    /// <summary>Starts a new game on day 1 with a polluted valley.</summary>
    public static Valley CreateNew(string name, string species, Random? random = null)
    {
        var valley = new Valley(new Pet { Name = name, Species = species }, [], [], [], [], [], random);
        valley.ScatterTrash();
        return valley;
    }

    // ---- Daily goals ----

    public bool IsTrashGoalDone => Trash.Count == 0;

    public bool AreAllGoalsDone => IsTrashGoalDone && Pet.WonGameToday && Pet.PlantedToday;

    // ---- Actions in the valley ----

    public string CollectTrash(int spot)
    {
        var piece = Trash.FirstOrDefault(t => t.Spot == spot);
        if (piece is null) return "Burada çöp kalmadı.";

        Trash.Remove(piece);
        string message = Trash.Count == 0
            ? "Tertemiz oldu! Şimdi bir oyun oynayalım mı?"
            : $"{Catalog.TrashOf(piece.Code).Name} toplandı. {Trash.Count} çöp kaldı.";

        return Change(message, seeds: 1, happiness: 2, health: 5, experience: 4);
    }

    public int PriceOf(PlantType plant) => Pet.Species == Catalog.Sprout ? plant.Price - 1 : plant.Price;

    public string AddPlant(int plot, PlantType type)
    {
        if (Plants.Any(p => p.Plot == plot)) return "Bu toprak dolu.";
        if (Pet.Seeds < PriceOf(type)) return $"Bunun için {PriceOf(type)} tohum gerekiyor.";

        Plants.Add(new Plant { Plot = plot, Code = type.Code, WateredToday = true });
        Pet.PlantedToday = true;
        return Change($"{type.Name} diktik. Yarın büyümüş olacak!",
            seeds: -PriceOf(type), health: type.HealthBonus, experience: 10);
    }

    public string WaterPlant(int plot)
    {
        var plant = Plants.FirstOrDefault(p => p.Plot == plot);
        if (plant is null) return "Burada bitki yok.";
        if (plant.WateredToday) return "Bunu bugün suladık.";
        if (Pet.Energy < WateringEnergy) return "Sulamak için enerjim kalmadı.";

        plant.WateredToday = true;
        CompleteRequests(RequestKind.Water, plant.Code);
        Pet.PlantedToday = true;
        return Change($"{Catalog.Plant(plant.Code).Name} suyunu içti!",
            energy: -WateringEnergy, health: 2, experience: 2);
    }

    public string Feed()
    {
        if (Pet.MealsToday >= MealsPerDay) return "Bugün iki kez yedim, karnım tok!";
        if (Pet.Energy >= Pet.MaxStat) return "Enerjim dolu, teşekkürler!";
        if (Pet.Seeds < MealPrice) return "Yeterli tohumumuz yok.";

        Pet.MealsToday++;
        return Change("Nam nam, çok lezzetli!", seeds: -MealPrice, energy: 25, happiness: 3);
    }

    public string Hug()
    {
        if (Pet.HugsToday >= HugsPerDay) return "Bugünlük bu kadar sevgi yeter!";

        Pet.HugsToday++;
        string message = Pet.HugsToday switch
        {
            1 => "Gıdıklandım!",
            2 => "Bir daha!",
            _ => "Seni seviyorum!"
        };
        return Change(message, happiness: 4);
    }

    // ---- Day and events ----

    /// <summary>Goes to the next morning. The streak grows only if all three goals are done.</summary>
    public string EndDay()
    {
        bool success = AreAllGoalsDone;
        int happinessLoss = Pet.Species == Catalog.Turtle ? 8 : 14;
        int healthLoss = 6 + Trash.Count * 3;

        Pet.PendingEvent = (Pet.Day - 1) % Catalog.Events.Count;
        Pet.Day++;
        Pet.Streak = success ? Pet.Streak + 1 : 0;
        Pet.WonGameToday = false;
        Pet.PlantedToday = false;
        Pet.MealsToday = 0;
        Pet.HugsToday = 0;
        Pet.TeasToday = 0;

        foreach (var plant in Plants)
        {
            plant.AgeInDays++;
            plant.WateredToday = false;
            AddToBasket(plant.Code);
        }
        ScatterTrash();
        AskForHelp();

        string message = success
            ? $"Günaydın! Zincir uzadı, {StreakReward} tohum kazandık."
            : "Günaydın! Dünkü hedefler yarım kaldı, zincir yeniden başlıyor.";
        return Change(message, seeds: success ? StreakReward : 0, energy: 60,
            happiness: -happinessLoss, health: -healthLoss);
    }

    public ValleyEvent? CurrentEvent => Pet.PendingEvent < 0 ? null : Catalog.Events[Pet.PendingEvent];

    public bool CanChoose(EventOption option) =>
        Pet.Seeds + option.Seeds >= 0 && Pet.Energy + option.Energy >= 0;

    public string ChooseOption(EventOption option)
    {
        if (CurrentEvent is null) return "Bugünkü kararı verdik.";
        if (!CanChoose(option)) return "Bunun için gücümüz yetmiyor.";

        Pet.PendingEvent = -1;
        return Change($"Karar verildi. {option.Effect}.",
            option.Seeds, option.Energy, option.Happiness, option.Health);
    }

    // ---- Mini games ----

    public int LevelOf(GameKind kind) => kind switch
    {
        GameKind.River => Pet.RiverLevel,
        GameKind.Memory => Pet.MemoryLevel,
        _ => Pet.SortLevel
    };

    public int RewardFor(GameKind kind)
    {
        int reward = 2 + LevelOf(kind) * 4;
        return Pet.Species == Catalog.Bee ? reward + 2 : reward;
    }

    public bool CanPlay => Pet.Energy >= GameEnergy;

    /// <summary>Takes the energy for one game. Returns false if the pet is too tired.</summary>
    public bool TryStartGame()
    {
        if (!CanPlay) return false;
        Pet.Energy -= GameEnergy;
        return true;
    }

    public string FinishGame(GameKind kind, bool won)
    {
        int level = LevelOf(kind);
        int reward = won ? RewardFor(kind) : 1;
        string text = "Bir dahaki sefere!";
        string news;

        if (won)
        {
            text = level < MiniGame.MaxLevel
                ? "Sonraki seviye açıldı, daha zor olacak."
                : "En yüksek seviyeyi geçtin.";
            Pet.WonGameToday = true;
            CompleteRequests(RequestKind.Game, kind.ToString());
            SetLevel(kind, Math.Min(MiniGame.MaxLevel, level + 1));
            news = Change("", seeds: reward, happiness: 15, health: 4, experience: 20 + 10 * level);
        }
        else
        {
            news = Change("", seeds: reward, happiness: 3, experience: 5);
        }

        // News such as "the egg opened" is more important than the usual text.
        return $"+{reward} tohum. {(news == "" ? text : news)}";
    }

    private void SetLevel(GameKind kind, int level)
    {
        if (kind == GameKind.River) Pet.RiverLevel = level;
        else if (kind == GameKind.Memory) Pet.MemoryLevel = level;
        else Pet.SortLevel = level;
    }

    // ---- Helpers ----

    /// <summary>Applies changes, keeps every value in its limits, then checks for growth and new animals.</summary>
    private string Change(string message, int seeds = 0, int energy = 0, int happiness = 0, int health = 0, int experience = 0)
    {
        var stageBefore = Pet.Stage;

        Pet.Seeds = Math.Max(0, Pet.Seeds + seeds);
        Pet.Energy = Math.Clamp(Pet.Energy + energy, 0, Pet.MaxStat);
        Pet.Happiness = Math.Clamp(Pet.Happiness + happiness, 0, Pet.MaxStat);
        Pet.ValleyHealth = Math.Clamp(Pet.ValleyHealth + health, 0, Pet.MaxStat);
        Pet.Experience += experience;

        var newcomer = WelcomeAnimals();
        if (newcomer is not null) return $"Yeni bir komşumuz var: {newcomer.Nickname}!";

        if (Pet.Stage != stageBefore)
            return Pet.Stage == PetStage.Baby ? "Çatırt! Yumurtadan çıktım!" : "Büyüdüm! Artık yetişkinim.";

        return message;
    }

    /// <summary>Adds every animal whose condition is met and returns the first new one.</summary>
    private AnimalType? WelcomeAnimals()
    {
        AnimalType? first = null;
        foreach (var animal in Catalog.Animals)
        {
            if (Neighbours.Any(n => n.Code == animal.Code) || !IsConditionMet(animal.Code)) continue;

            Neighbours.Add(new Neighbour { Code = animal.Code });
            first ??= animal;
        }
        return first;
    }

    private bool IsConditionMet(string animalCode) => animalCode switch
    {
        "kelebek" => GrownPlants("papatya") >= 2,
        "kirpi" => GrownPlants("cali") >= 1,
        "kus" => GrownPlants("agac") >= 1,
        "balik" => Pet.ValleyHealth >= 60,
        "kurbaga" => Pet.ValleyHealth >= 80,
        "tavsan" => Pet.Streak >= 3,
        _ => false
    };

    private int GrownPlants(string code) => Plants.Count(p => p.Code == code && p.AgeInDays > 0);

    /// <summary>Replaces the trash with five random pieces on five random spots.</summary>
    private void ScatterTrash()
    {
        var types = Catalog.Trash.OrderBy(_ => _random.Next()).ToList();
        var spots = Enumerable.Range(0, TrashSpotCount).OrderBy(_ => _random.Next()).ToList();

        Trash.Clear();
        for (int i = 0; i < TrashPerDay; i++)
            Trash.Add(new TrashPiece { Spot = spots[i], Code = types[i].Code });
    }
}
