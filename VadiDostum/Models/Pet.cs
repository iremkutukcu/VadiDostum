using SQLite;

namespace VadiDostum.Models;

/// <summary>The character and the daily progress. The table always has one row.</summary>
[Table("pet")]
public class Pet
{
    public const int MaxStat = 100;
    public const int BabyExperience = 40;
    public const int GrownExperience = 200;
    public const string NaturalColor = "natural";
    public const string NoAccessory = "none";

    [PrimaryKey]
    public int Id { get; set; } = 1;

    public string Name { get; set; } = "";
    public string Species { get; set; } = "";

    // How it looks. The choices are in Catalog.Colors and Catalog.Accessories.
    public string Color { get; set; } = NaturalColor;
    public string Accessory { get; set; } = NoAccessory;

    public int Happiness { get; set; } = 55;
    public int Energy { get; set; } = 80;
    public int ValleyHealth { get; set; } = 22;
    public int Experience { get; set; }
    public int Seeds { get; set; } = 3;

    public int Day { get; set; } = 1;
    public int Streak { get; set; }

    // What happened today. EndDay resets these.
    public bool WonGameToday { get; set; }
    public bool PlantedToday { get; set; }
    public int MealsToday { get; set; }
    public int HugsToday { get; set; }
    public int TeasToday { get; set; }

    public int RiverLevel { get; set; } = 1;
    public int MemoryLevel { get; set; } = 1;
    public int SortLevel { get; set; } = 1;

    /// <summary>Code of the event waiting for an answer. Empty if there is none.</summary>
    public string PendingEvent { get; set; } = "";

    // Every decision adds one point to one of these.
    public int Kindness { get; set; }
    public int Bravery { get; set; }
    public int Cleverness { get; set; }

    /// <summary>The nature of the pet comes from the decisions of the player.</summary>
    [Ignore]
    public string Nature
    {
        get
        {
            int most = Math.Max(Kindness, Math.Max(Bravery, Cleverness));
            if (most == 0) return "Huyu henüz belli değil";
            if (most == Kindness) return "Şefkatli: vadinin yumuşak kalbi";
            if (most == Bravery) return "Cesur: şansı daha çok yaver gider";
            return "Akıllı: her tohumun hesabını bilir";
        }
    }

    [Ignore]
    public PetStage Stage =>
        Experience < BabyExperience ? PetStage.Egg :
        Experience < GrownExperience ? PetStage.Baby : PetStage.Grown;

    [Ignore]
    public string StageName => Stage switch
    {
        PetStage.Egg => "Yumurta",
        PetStage.Baby => "Yavru",
        _ => "Yetişkin"
    };

    /// <summary>How close the pet is to the next stage, from 0 to 100.</summary>
    [Ignore]
    public int Growth => Stage switch
    {
        PetStage.Egg => Experience * 100 / BabyExperience,
        PetStage.Baby => (Experience - BabyExperience) * 100 / (GrownExperience - BabyExperience),
        _ => 100
    };

    /// <summary>Points still needed to grow. A grown pet needs none.</summary>
    [Ignore]
    public int PointsToGrow => Stage switch
    {
        PetStage.Egg => BabyExperience - Experience,
        PetStage.Baby => GrownExperience - Experience,
        _ => 0
    };

    /// <summary>Picture name, for example "turtle_rose_baby_happy.png".</summary>
    [Ignore]
    public string Image
    {
        get
        {
            if (Stage == PetStage.Egg) return $"{Species}_{Color}_egg.png";

            string stage = Stage == PetStage.Baby ? "baby" : "grown";
            string mood = Happiness >= 60 ? "happy" : Happiness >= 30 ? "ok" : "sad";
            return $"{Species}_{Color}_{stage}_{mood}.png";
        }
    }

    /// <summary>Picture that is put on top of the pet, for example "crown_turtle_baby.png".</summary>
    [Ignore]
    public string? AccessoryImage
    {
        get
        {
            if (Accessory == NoAccessory) return null;
            if (Stage == PetStage.Egg) return $"{Accessory}_egg.png";

            string stage = Stage == PetStage.Baby ? "baby" : "grown";
            return $"{Accessory}_{Species}_{stage}.png";
        }
    }

    [Ignore]
    public PetLook Look => new(Image, AccessoryImage);
}

public enum PetStage { Egg, Baby, Grown }

/// <summary>The two pictures that make the pet. The PetView control shows them.</summary>
public record PetLook(string Image, string? AccessoryImage);
