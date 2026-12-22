using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.Tests;

public class MiniGameTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void River_CanBeWon_ByTappingOnlyTrash(int level)
    {
        var game = new RiverGame(level, new Random(level));

        while (!game.IsOver)
        {
            game.Tick();
            for (int i = 0; i < game.Cells.Length; i++)
                if (game.Cells[i] is { IsAnimal: false }) game.Tap(i);
        }

        Assert.True(game.IsWon);
    }

    [Fact]
    public void River_IsLost_WhenNothingIsTapped()
    {
        var game = new RiverGame(1, new Random(1));

        while (!game.IsOver) game.Tick();

        Assert.False(game.IsWon);
        Assert.Equal(0, game.Score);
    }

    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 6)]
    [InlineData(3, 8)]
    public void Memory_IsWon_WhenAllPairsAreFound(int level, int pairs)
    {
        var game = new MemoryGame(level, new Random(level));
        Assert.Equal(pairs * 2, game.Cards.Count);

        foreach (var pair in game.Cards.GroupBy(c => c.Image).ToList())
            foreach (var card in pair) game.Flip(game.Cards.IndexOf(card));

        Assert.True(game.IsWon);
    }

    [Fact]
    public void Memory_WrongPair_ClosesAfterAShortTime()
    {
        var game = new MemoryGame(1, new Random(1));
        int other = game.Cards.FindIndex(c => c.Image != game.Cards[0].Image);

        game.Flip(0);
        game.Flip(other);
        Assert.True(game.Cards[0].IsOpen);
        for (int i = 0; i < 12; i++) game.Tick();

        Assert.False(game.Cards[0].IsOpen);
        Assert.Equal(9, game.MovesLeft);
    }

    [Fact]
    public void Memory_IsLost_WhenMovesRunOut()
    {
        var game = new MemoryGame(1, new Random(1));
        int other = game.Cards.FindIndex(c => c.Image != game.Cards[0].Image);

        while (!game.IsOver)
        {
            game.Flip(0);
            game.Flip(other);
            for (int i = 0; i < 12; i++) game.Tick();
        }

        Assert.False(game.IsWon);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Sort_IsWon_WithRightBins(int level)
    {
        var game = new SortGame(level, new Random(level));

        while (!game.IsOver) game.Sort(game.CurrentItem.Bin);

        Assert.True(game.IsWon);
        Assert.Equal(3, game.Lives);
    }

    [Fact]
    public void Sort_IsLost_AfterThreeTimeouts()
    {
        var game = new SortGame(1, new Random(1));

        while (!game.IsOver) game.Tick();

        Assert.False(game.IsWon);
        Assert.Equal(0, game.Lives);
    }

    [Fact]
    public void GiveUp_AfterTheEnd_DoesNotChangeTheResult()
    {
        var game = new SortGame(1, new Random(1));
        while (!game.IsOver) game.Sort(game.CurrentItem.Bin);

        game.GiveUp();

        Assert.True(game.IsWon);
    }
}
