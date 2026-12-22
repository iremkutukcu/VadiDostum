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
    [PrimaryKey]
    public string Code { get; set; } = "";
}
