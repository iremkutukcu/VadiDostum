using SQLite;

namespace VadiDostum.Models;

/// <summary>A plant growing in one of the six plots.</summary>
[Table("plants")]
public class Plant
{
    [PrimaryKey]
    public int Plot { get; set; }

    public string Code { get; set; } = "";
    public int AgeInDays { get; set; }
    public bool WateredToday { get; set; }
}

/// <summary>A piece of trash lying in the valley.</summary>
[Table("trash")]
public class TrashPiece
{
    [PrimaryKey]
    public int Spot { get; set; }

    public string Code { get; set; } = "";
}

/// <summary>An animal that has moved into the valley.</summary>
[Table("animals")]
public class Neighbour
{
    public const int BestFriendship = 5;

    [PrimaryKey]
    public string Code { get; set; } = "";

    /// <summary>Number of hearts, from 0 to 5. It grows with every request you help with.</summary>
    public int Friendship { get; set; }

    /// <summary>Number of the request in Catalog.Requests, or -1 if there is none.</summary>
    public int Request { get; set; } = -1;

    public bool IsRequestDone { get; set; }
}

/// <summary>Tea ingredients in the basket. The code is the plant they come from.</summary>
[Table("basket")]
public class BasketItem
{
    [PrimaryKey]
    public string PlantCode { get; set; } = "";

    public int Count { get; set; }
}

/// <summary>A piece of furniture that stands in the cottage.</summary>
[Table("furniture")]
public class OwnedFurniture
{
    [PrimaryKey]
    public string Code { get; set; } = "";
}

/// <summary>One line of the diary: a decision or something important that happened.</summary>
[Table("diary")]
public class DiaryEntry
{
    [PrimaryKey]
    public int Number { get; set; }

    public int Day { get; set; }
    public string Text { get; set; } = "";

    /// <summary>Which event it was, or empty for other news.</summary>
    public string EventCode { get; set; } = "";
}

/// <summary>An event that will come later because of a decision.</summary>
[Table("promises")]
public class Promise
{
    [PrimaryKey]
    public string EventCode { get; set; } = "";

    public int Day { get; set; }
}
