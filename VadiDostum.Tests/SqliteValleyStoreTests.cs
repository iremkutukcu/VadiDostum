using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.Tests;

public class SqliteValleyStoreTests
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"valley-{Guid.NewGuid()}.db3");

    [Fact]
    public async Task Load_WithEmptyDatabase_ReturnsNull()
    {
        Assert.Null(await new SqliteValleyStore(_path).LoadAsync());
    }

    [Fact]
    public async Task SavedValley_IsTheSameAfterRestart()
    {
        var session = new GameSession(new SqliteValleyStore(_path));
        await session.StartNewAsync("Mısra", Catalog.Bee);
        session.Valley!.Pet.Seeds = 50;
        session.Valley.AddPlant(2, Catalog.Plant("cali"));
        session.Valley.CollectTrash(session.Valley.Trash[0].Spot);
        session.Valley.EndDay();
        session.Valley.Promises.Add(new Promise { EventCode = "bal", Day = 5 });
        session.Valley.BuyFurniture(Catalog.Furniture[0]);
        session.Valley.Pet.Accessory = "bow";
        session.Valley.Neighbours[0].Friendship = 2;
        await session.SaveAsync();
        await session.SaveAsync();

        // A new store on the same file is what happens when the app is opened again.
        var valley = await new SqliteValleyStore(_path).LoadAsync();

        Assert.NotNull(valley);
        Assert.Equal("Mısra", valley.Pet.Name);
        Assert.Equal(2, valley.Pet.Day);
        Assert.Equal(1, Assert.Single(valley.Plants).AgeInDays);
        Assert.Equal(Valley.TrashPerDay, valley.Trash.Count);
        Assert.Equal("Kirpi", Catalog.Animal(Assert.Single(valley.Neighbours).Code).Name);
        Assert.NotNull(valley.CurrentEvent);
        Assert.Equal(5, Assert.Single(valley.Promises).Day);
        Assert.Equal(session.Valley.Diary.Select(d => d.Text), valley.Diary.Select(d => d.Text));
        Assert.Equal(1, valley.CountInBasket("cali"));
        Assert.True(valley.HasFurniture(Catalog.Furniture[0].Code));
        Assert.Equal("bow", valley.Pet.Accessory);
        Assert.Equal(2, valley.Neighbours[0].Friendship);
    }

    [Fact]
    public async Task Delete_RemovesTheGame()
    {
        var session = new GameSession(new SqliteValleyStore(_path));
        await session.StartNewAsync("Mısra", Catalog.Sprout);

        await session.DeleteAsync();

        Assert.False(await session.LoadAsync());
    }
}
