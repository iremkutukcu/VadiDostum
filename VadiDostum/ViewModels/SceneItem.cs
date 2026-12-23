namespace VadiDostum.ViewModels;

public enum SceneItemKind { Animal, Plant, EmptyPlot, Trash }

/// <summary>One picture in the valley. Number is the plot or the trash spot.</summary>
public record SceneItem(SceneItemKind Kind, int Number, string Image, string Description, Rect Bounds);

/// <summary>
/// Where things stand in the valley. The background was drawn on a 390 x 844 screen,
/// so positions are turned into ratios (0 to 1) and fit every screen size.
/// </summary>
public static class SceneLayout
{
    private const double DesignWidth = 390;
    private const double DesignHeight = 844;
    private const double TrashSize = 56;
    private const double SeedlingSize = 56;
    private const double MarkSize = 30;

    // Bottom centre of each plot.
    private static readonly Point[] Plots =
        [new(44, 508), new(114, 490), new(178, 470), new(56, 578), new(348, 492), new(182, 710)];

    private static readonly Point[] TrashSpots =
        [new(232, 428), new(176, 468), new(290, 452), new(124, 530), new(66, 594), new(196, 368), new(14, 392), new(130, 590)];

    private static readonly Dictionary<string, Rect> Animals = new()
    {
        ["kelebek"] = new(84, 384, 50, 50),
        ["kirpi"] = new(6, 584, 60, 60),
        ["kus"] = new(150, 262, 50, 50),
        ["balik"] = new(14, 664, 52, 52),
        ["kurbaga"] = new(84, 648, 48, 48),
        ["tavsan"] = new(268, 352, 50, 50)
    };

    public static Rect Animal(string code) => ToRatio(Animals[code]);

    /// <summary>The small sign above an animal that has a request.</summary>
    public static Rect Mark(string code) =>
        ToRatio(new Rect(Animals[code].Center.X - MarkSize / 2, Animals[code].Y - MarkSize + 4, MarkSize, MarkSize));

    public static Rect Trash(int spot) =>
        ToRatio(new Rect(TrashSpots[spot].X, TrashSpots[spot].Y, TrashSize, TrashSize));

    public static Rect Plant(int plot, double size) =>
        ToRatio(new Rect(Plots[plot].X - size / 2, Plots[plot].Y - size, size, size));

    public static Rect Seedling(int plot) => Plant(plot, SeedlingSize);

    public static Rect EmptyPlot(int plot) =>
        ToRatio(new Rect(Plots[plot].X - 34, Plots[plot].Y - 46, 68, 49));

    private static Rect ToRatio(Rect r) =>
        new(r.X / (DesignWidth - r.Width), r.Y / (DesignHeight - r.Height), r.Width, r.Height);
}
