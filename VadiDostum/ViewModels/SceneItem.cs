using VadiDostum.Models;

namespace VadiDostum.ViewModels;

public enum SceneItemKind { Animal, Plant, EmptyPlot, Trash }

/// <summary>One picture in the valley. Number is the plot, the trash spot or the animal.</summary>
public record SceneItem(SceneItemKind Kind, int Number, string Image, string Description, Rect Bounds);

/// <summary>
/// Where things stand in the valley, the cottage, the river and on the belt. Every picture has a fixed size,
/// so every position is a simple number. Fit() then scales the whole picture to the window.
/// </summary>
public static class SceneLayout
{
    private const double TrashSize = 54;
    private const double SeedlingSize = 60;
    private const double AnimalSize = 58;
    private const double MarkSize = 32;

    public static readonly Rect ValleyBounds = new(0, 0, 372, 540);
    public static readonly Rect RoomBounds = new(0, 0, 372, 336);
    public static readonly Rect RiverBounds = new(0, 0, 372, 480);
    public static readonly Rect BeltBounds = new(0, 0, 372, 330);

    /// <summary>Size of the pictures that move in the river and on the belt.</summary>
    public const double MovingSize = 78;

    // Bottom centre of each plot.
    private static readonly Point[] Plots =
        [new(42, 344), new(42, 420), new(42, 502), new(212, 378), new(166, 476), new(286, 348)];

    private static readonly Point[] TrashSpots =
        [new(78, 280), new(286, 212), new(318, 256), new(200, 284), new(80, 362), new(134, 424), new(70, 446), new(238, 296)];

    private static readonly Dictionary<string, Point> Animals = new()
    {
        ["kelebek"] = new(196, 128),
        ["kirpi"] = new(78, 480),
        ["kus"] = new(288, 126),
        ["balik"] = new(300, 288),
        ["kurbaga"] = new(250, 226),
        ["tavsan"] = new(190, 198)
    };

    private static readonly Dictionary<string, Rect> Furniture = new()
    {
        ["hali"] = new(116, 262, 228, 66),
        ["kitaplik"] = new(282, 92, 84, 150),
        ["tablo"] = new(18, 34, 72, 60),
        ["lamba"] = new(240, 104, 54, 138),
        ["koltuk"] = new(118, 146, 120, 102),
        ["cicek"] = new(14, 252, 54, 72)
    };

    public static Rect Animal(string code) => new(Animals[code].X, Animals[code].Y, AnimalSize, AnimalSize);

    /// <summary>The small sign above an animal that has a request.</summary>
    public static Rect Mark(string code) =>
        new(Animals[code].X + (AnimalSize - MarkSize) / 2, Animals[code].Y - MarkSize + 8, MarkSize, MarkSize);

    public static Rect Trash(int spot) => new(TrashSpots[spot].X, TrashSpots[spot].Y, TrashSize, TrashSize);

    public static Rect Plant(int plot, double size) =>
        new(Plots[plot].X - size / 2, Plots[plot].Y - size, size, size);

    public static Rect Seedling(int plot) => Plant(plot, SeedlingSize);

    public static Rect EmptyPlot(int plot) => new(Plots[plot].X - 34, Plots[plot].Y - 44, 68, 44);

    public static Rect FurnitureOf(string code) => Furniture[code];

    /// <summary>In the river things move down, from above the picture to below it, and swing a little.</summary>
    public static Point InRiver(MovingItem item)
    {
        const double bank = 28;
        double laneWidth = (RiverBounds.Width - 2 * bank - MovingSize) / (RiverGame.Lanes - 1);
        double swing = 5 * Math.Sin(item.Position * 12);
        return new(bank + item.Lane * laneWidth + swing,
            item.Position * (RiverBounds.Height + MovingSize) - MovingSize);
    }

    /// <summary>On the belt things move from the left side to the hole on the right.</summary>
    public static Point OnBelt(MovingItem item) =>
        new(item.Position * (BeltBounds.Width - 48 + MovingSize) - MovingSize, 135);

    /// <summary>Makes the scene as large as the free area allows and wraps the frame around it.</summary>
    public static void Fit(View scene, View frame, Rect size, double width, double height)
    {
        const double border = 6;
        double scale = Math.Min((width - border) / size.Width, (height - border) / size.Height);
        if (scale <= 0) return;

        scene.Scale = scale;
        frame.WidthRequest = size.Width * scale + border;
        frame.HeightRequest = size.Height * scale + border;
    }
}
