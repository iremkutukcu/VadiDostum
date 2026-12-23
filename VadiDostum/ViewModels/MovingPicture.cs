using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using VadiDostum.Models;

namespace VadiDostum.ViewModels;

/// <summary>The picture of a moving item. X and Y are its place on the board.</summary>
public partial class MovingPicture : ObservableObject
{
    public MovingPicture(MovingItem item)
    {
        Item = item;
    }

    public MovingItem Item { get; }
    public string Image => Item.Image;

    [ObservableProperty] private double _x;
    [ObservableProperty] private double _y;

    /// <summary>Makes the pictures match the items of the game, then moves every picture to its place.</summary>
    public static void Update(ObservableCollection<MovingPicture> pictures, List<MovingItem> items, Func<MovingItem, Point> placeOf)
    {
        foreach (var old in pictures.Where(p => !items.Contains(p.Item)).ToList())
            pictures.Remove(old);

        foreach (var item in items.Where(i => pictures.All(p => p.Item != i)).ToList())
            pictures.Add(new MovingPicture(item));

        foreach (var picture in pictures)
        {
            var place = placeOf(picture.Item);
            picture.X = place.X;
            picture.Y = place.Y;
        }
    }
}
