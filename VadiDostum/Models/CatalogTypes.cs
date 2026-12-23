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

public record PlantType(string Code, string Name, int Price, int HealthBonus, int Size, string Ingredient)
{
    public string IngredientImage => $"tea_{Code}.png";

    public string Image => $"plant_{Code}.png";
}

/// <summary>Nickname, personality and greeting are used when the animal moves in as a neighbour.</summary>
public record AnimalType(string Code, string Name, string HowToMeet, string Fact,
    string Nickname, string Personality, string Greeting)
{
    public string Image => $"animal_{Code}.png";
}

/// <summary>A tea and the ingredients it needs, written as plant codes.</summary>
public record TeaRecipe(string Code, string Name, string[] Ingredients, int Happiness, int Energy);

/// <summary>Something for the cottage. It always stands at the same place in the room.</summary>
public record FurnitureType(string Code, string Name, int Price)
{
    public string Image => $"room_{Code}.png";
}

public enum RequestKind { Tea, Water, Game }

/// <summary>A small wish of a neighbour. Target is a tea, a plant or a game.</summary>
public record NeighbourRequest(RequestKind Kind, string Target, string Text);

/// <summary>One answer to a morning event and what it changes.</summary>
public record EventOption(string Text, string Effect, int Seeds = 0, int Energy = 0, int Happiness = 0, int Health = 0);

public record ValleyEvent(string Title, string Text, List<EventOption> Options);
