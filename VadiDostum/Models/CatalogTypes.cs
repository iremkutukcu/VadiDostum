namespace VadiDostum.Models;

// These records describe things that never change while the game runs.
// The full lists are in Services/Catalog.cs.

public record PetSpecies(string Code, string Name, string Personality, string Power);

/// <summary>A colour or an accessory the player can choose.</summary>
public record LookOption(string Code, string Name);

public record TrashType(string Code, string Name, string Bin)
{
    public string Image => $"trash_{Code}.png";
}

public record PlantType(string Code, string Name, int Price, int HealthBonus, int Size)
{
    public string Image => $"plant_{Code}.png";
}

public record AnimalType(string Code, string Name, string HowToMeet, string Fact)
{
    public string Image => $"animal_{Code}.png";
}

/// <summary>One answer to a morning event and what it changes.</summary>
public record EventOption(string Text, string Effect, int Seeds = 0, int Energy = 0, int Happiness = 0, int Health = 0);

public record ValleyEvent(string Title, string Text, List<EventOption> Options);
