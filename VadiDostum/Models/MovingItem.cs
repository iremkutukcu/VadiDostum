namespace VadiDostum.Models;

/// <summary>Something that moves over the board. Position goes from 0 (start) to 1 (end).</summary>
public class MovingItem
{
    public string Image { get; init; } = "";
    public double Position { get; set; }

    /// <summary>In the river: which part of the water, from left to right.</summary>
    public int Lane { get; init; }
    public bool IsAnimal { get; init; }

    /// <summary>On the belt: which kind of waste it is.</summary>
    public TrashType? Trash { get; init; }
}
