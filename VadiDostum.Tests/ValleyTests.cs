using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.Tests;

public class ValleyTests
{
    private static Valley NewValley(string species = Catalog.Turtle) =>
        Valley.CreateNew("Mısra", species, new Random(1));

    private static void CollectAll(Valley valley)
    {
        foreach (var piece in valley.Trash.ToList()) valley.CollectTrash(piece.Spot);
    }

    private static void CompleteGoals(Valley valley)
    {
        CollectAll(valley);
        valley.FinishGame(GameKind.River, won: true);
        if (valley.Plants.Count == 0) valley.AddPlant(0, Catalog.Plant("papatya"));
        else valley.WaterPlant(valley.Plants[0].Plot);
    }

    [Fact]
    public void NewValley_HasFivePiecesOnDifferentSpots()
    {
        var valley = NewValley();

        Assert.Equal(Valley.TrashPerDay, valley.Trash.Select(t => t.Spot).Distinct().Count());
        Assert.Equal(PetStage.Egg, valley.Pet.Stage);
    }

    [Fact]
    public void CollectTrash_GivesSeedAndHealth_OnlyOnce()
    {
        var valley = NewValley();
        int spot = valley.Trash[0].Spot;

        valley.CollectTrash(spot);
        valley.CollectTrash(spot);

        Assert.Equal(4, valley.Trash.Count);
        Assert.Equal(4, valley.Pet.Seeds);
        Assert.Equal(27, valley.Pet.ValleyHealth);
    }

    [Fact]
    public void AddPlant_WithoutEnoughSeeds_ChangesNothing()
    {
        var valley = NewValley();

        valley.AddPlant(0, Catalog.Plant("agac"));

        Assert.Empty(valley.Plants);
        Assert.Equal(3, valley.Pet.Seeds);
        Assert.False(valley.Pet.PlantedToday);
    }

    [Fact]
    public void Sprout_BuysPlantsCheaper()
    {
        var valley = NewValley(Catalog.Sprout);

        valley.AddPlant(0, Catalog.Plant("papatya"));

        Assert.Single(valley.Plants);
        Assert.Equal(0, valley.Pet.Seeds);
    }

    [Fact]
    public void Feed_IsLimitedToTwoMealsADay()
    {
        var valley = NewValley();
        valley.Pet.Seeds = 20;
        valley.Pet.Energy = 10;

        for (int i = 0; i < 5; i++) valley.Feed();

        Assert.Equal(16, valley.Pet.Seeds);
        Assert.Equal(60, valley.Pet.Energy);
    }

    [Fact]
    public void EndDay_WithAllGoals_ExtendsStreakAndPays()
    {
        var valley = NewValley();
        CompleteGoals(valley);
        int seeds = valley.Pet.Seeds;

        valley.EndDay();

        Assert.Equal(1, valley.Pet.Streak);
        Assert.Equal(seeds + Valley.StreakReward, valley.Pet.Seeds);
        Assert.Equal(2, valley.Pet.Day);
        Assert.False(valley.AreAllGoalsDone);
    }

    [Fact]
    public void EndDay_WithMissingGoal_ResetsStreak()
    {
        var valley = NewValley();
        valley.Pet.Streak = 4;
        CollectAll(valley);

        valley.EndDay();

        Assert.Equal(0, valley.Pet.Streak);
    }

    [Fact]
    public void NeglectedValley_NeverGoesBelowZero()
    {
        var valley = NewValley(Catalog.Bee);

        for (int day = 0; day < 40; day++)
        {
            valley.EndDay();
            valley.ChooseOption(valley.CurrentEvent!.Options.First(valley.CanChoose));
        }

        Assert.InRange(valley.Pet.Happiness, 0, 100);
        Assert.InRange(valley.Pet.ValleyHealth, 0, 100);
        Assert.InRange(valley.Pet.Energy, 0, 100);
    }

    [Fact]
    public void EveryEvent_HasAnOptionThatIsAlwaysPossible()
    {
        var valley = NewValley();
        valley.Pet.Seeds = 0;
        valley.Pet.Energy = 0;

        Assert.All(Catalog.Events, e => Assert.Contains(e.Options, valley.CanChoose));
    }

    [Fact]
    public void Event_CanBeAnsweredOnlyOnce()
    {
        var valley = NewValley();
        valley.EndDay();
        var sell = Catalog.Events[0].Options[1];

        valley.ChooseOption(sell);
        int seeds = valley.Pet.Seeds;
        valley.ChooseOption(sell);

        Assert.Equal(seeds, valley.Pet.Seeds);
        Assert.Null(valley.CurrentEvent);
    }

    [Fact]
    public void TryStartGame_WhenTired_ReturnsFalse()
    {
        var valley = NewValley();
        valley.Pet.Energy = Valley.GameEnergy - 1;

        Assert.False(valley.TryStartGame());
        Assert.Equal(Valley.GameEnergy - 1, valley.Pet.Energy);
    }

    [Theory]
    [InlineData(Catalog.Turtle, 6)]
    [InlineData(Catalog.Bee, 8)]
    public void FinishGame_Won_PaysAndOpensNextLevel(string species, int reward)
    {
        var valley = NewValley(species);

        valley.FinishGame(GameKind.Sort, won: true);

        Assert.Equal(3 + reward, valley.Pet.Seeds);
        Assert.Equal(2, valley.LevelOf(GameKind.Sort));
        Assert.Equal(1, valley.LevelOf(GameKind.River));
    }

    [Fact]
    public void FinishGame_AlwaysTellsTheReward_EvenWhenTheEggOpens()
    {
        var valley = NewValley();
        valley.Pet.Experience = Pet.BabyExperience - 1;

        string message = valley.FinishGame(GameKind.River, won: true);

        Assert.Equal(PetStage.Baby, valley.Pet.Stage);
        Assert.StartsWith("+6 tohum", message);
        Assert.Contains("Yumurtadan", message);
    }

    [Fact]
    public void FinishGame_Lost_GivesOneSeedButNotTheGoal()
    {
        var valley = NewValley();

        valley.FinishGame(GameKind.Memory, won: false);

        Assert.Equal(4, valley.Pet.Seeds);
        Assert.False(valley.Pet.WonGameToday);
        Assert.Equal(1, valley.Pet.MemoryLevel);
    }

    [Theory]
    [InlineData(0, PetStage.Egg, 40)]
    [InlineData(39, PetStage.Egg, 1)]
    [InlineData(40, PetStage.Baby, 160)]
    [InlineData(200, PetStage.Grown, 0)]
    public void Pet_GrowsWithExperience(int experience, PetStage stage, int pointsToGrow)
    {
        var pet = new Pet { Experience = experience };

        Assert.Equal(stage, pet.Stage);
        Assert.Equal(pointsToGrow, pet.PointsToGrow);
    }

    [Fact]
    public void SevenGoodDays_BringAllAnimalsAndAGrownPet()
    {
        var valley = NewValley();
        string[] plan = ["papatya", "cali", "papatya", "agac"];

        for (int day = 0; day < 7; day++)
        {
            if (day < plan.Length)
            {
                valley.Pet.Seeds += 11;
                valley.AddPlant(day, Catalog.Plant(plan[day]));
            }
            CompleteGoals(valley);
            valley.EndDay();
        }

        Assert.Equal(7, valley.Pet.Streak);
        Assert.Equal(Catalog.Animals.Count, valley.Neighbours.Count);
        Assert.Equal(PetStage.Grown, valley.Pet.Stage);
    }

    [Fact]
    public void Look_UsesTheChosenColorAndAccessory()
    {
        var pet = Valley.CreateNew("Mısra", Catalog.Turtle).Pet;
        Assert.Equal(new PetLook("turtle_natural_egg.png", null), pet.Look);

        pet.Color = "rose";
        pet.Accessory = "crown";
        Assert.Equal(new PetLook("turtle_rose_egg.png", "crown_egg.png"), pet.Look);

        pet.Experience = Pet.BabyExperience;
        pet.Happiness = 90;
        Assert.Equal(new PetLook("turtle_rose_baby_happy.png", "crown_turtle_baby.png"), pet.Look);
    }

    [Fact]
    public void EveryLook_HasItsPictures()
    {
        // Walk up from bin/ to the folder of the solution.
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(folder.FullName, "VadiDostum", "Resources"))) folder = folder.Parent!;
        string images = Path.Combine(folder.FullName, "VadiDostum", "Resources", "Images");

        foreach (var species in Catalog.Species)
        foreach (var color in Catalog.Colors)
        foreach (var accessory in Catalog.Accessories)
        foreach (int experience in new[] { 0, Pet.BabyExperience, Pet.GrownExperience })
        foreach (int happiness in new[] { 90, 45, 10 })
        {
            var pet = new Pet
            {
                Species = species.Code, Color = color.Code, Accessory = accessory.Code,
                Experience = experience, Happiness = happiness
            };
            foreach (var picture in new[] { pet.Look.Image, pet.Look.AccessoryImage })
            {
                if (picture is null) continue;
                Assert.True(File.Exists(Path.Combine(images, Path.ChangeExtension(picture, ".svg"))), picture);
            }
        }
    }
}
