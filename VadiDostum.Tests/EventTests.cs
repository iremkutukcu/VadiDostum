using VadiDostum.Models;
using VadiDostum.Services;

namespace VadiDostum.Tests;

public class EventTests
{
    private static Valley NewValley(int luck = 1) => Valley.CreateNew("Mısra", Catalog.Turtle, new Random(luck));

    [Fact]
    public void EveryEvent_HasAnOptionThatIsAlwaysPossible()
    {
        var valley = NewValley();
        valley.Pet.Seeds = 0;
        valley.Pet.Energy = 0;

        Assert.All(EventCatalog.All, e => Assert.Contains(e.Options, valley.CanChoose));
    }

    [Fact]
    public void EventCatalog_HasNoMistakes()
    {
        Assert.Equal(EventCatalog.All.Count, EventCatalog.All.Select(e => e.Code).Distinct().Count());

        var options = EventCatalog.All.SelectMany(e => e.Options).ToList();
        // A risk needs a bad outcome, and a bad outcome needs a risk.
        Assert.All(options, o => Assert.Equal(o.Risk > 0, o.Bad is not null));

        // Every promised event exists, and every follow-up is promised by some decision.
        var promised = options.Where(o => o.Good.Later is not null).Select(o => o.Good.Later!).Order().ToList();
        var followUps = EventCatalog.All.Where(e => e.IsFollowUp).Select(e => e.Code).Order().ToList();
        Assert.Equal(followUps, promised);
    }

    [Fact]
    public void EveryEvent_HasItsPicture()
    {
        Assert.All(EventCatalog.All, e => Assert.True(File.Exists(Pictures.PathOf(e.Image)), e.Image));
    }

    [Fact]
    public void Decision_CanBeMadeOnlyOnce()
    {
        var valley = NewValley();
        valley.Pet.PendingEvent = "firtina";
        var sell = valley.CurrentEvent!.Options[1];

        Assert.NotNull(valley.ChooseOption(sell));
        int seeds = valley.Pet.Seeds;

        Assert.Null(valley.ChooseOption(sell));
        Assert.Equal(seeds, valley.Pet.Seeds);
        Assert.Null(valley.CurrentEvent);
    }

    [Fact]
    public void Decision_ComesBackSomeDaysLater()
    {
        var valley = NewValley();
        valley.Pet.Seeds = 5;
        valley.Pet.PendingEvent = "firtina";
        valley.ChooseOption(valley.CurrentEvent!.Options[2]);
        Assert.Equal(0, valley.Pet.Seeds);

        valley.EndDay();
        valley.EndDay();
        Assert.NotEqual("fidan_meyve", valley.Pet.PendingEvent);

        valley.EndDay();
        Assert.Equal("fidan_meyve", valley.Pet.PendingEvent);
        Assert.Empty(valley.Promises);
    }

    [Fact]
    public void RiskyDecision_CanEndWellOrBadly()
    {
        var results = new List<string>();
        for (int luck = 0; luck < 30; luck++)
        {
            var valley = NewValley(luck);
            valley.Pet.PendingEvent = "kuraklik";
            results.Add(valley.ChooseOption(valley.CurrentEvent!.Options[2])!.Text);
        }

        Assert.Equal(2, results.Distinct().Count());
    }

    [Fact]
    public void Bravery_LowersTheRisk_ButNeverToZero()
    {
        var valley = NewValley();
        var dance = EventCatalog.Find("kuraklik")!.Options[2];
        Assert.Equal(50, valley.RiskOf(dance));

        valley.Pet.Bravery = 3;
        Assert.Equal(38, valley.RiskOf(dance));

        valley.Pet.Bravery = 100;
        Assert.Equal(5, valley.RiskOf(dance));
        Assert.Equal(0, valley.RiskOf(EventCatalog.Find("kuraklik")!.Options[0]));
    }

    [Fact]
    public void Decisions_MakeTheNature_AndFillTheDiary()
    {
        var valley = NewValley();
        Assert.StartsWith("Huyu", valley.Pet.Nature);

        valley.Pet.PendingEvent = "yildiz";
        valley.ChooseOption(valley.CurrentEvent!.Options[1]);

        Assert.StartsWith("Akıllı", valley.Pet.Nature);
        Assert.Contains(valley.Diary, line => line.EventCode == "yildiz" && line.Text.Contains("Bol tohum dile"));
    }

    [Fact]
    public void Events_DoNotRepeatSoon()
    {
        var valley = NewValley();
        var seen = new List<string>();
        for (int day = 0; day < 30; day++)
        {
            valley.EndDay();
            seen.Add(valley.Pet.PendingEvent);
            // Only options without a promise, so every event here is a random one.
            valley.Pet.Seeds = valley.Pet.Energy = 100;
            valley.ChooseOption(valley.CurrentEvent!.Options.First(o => o.Good.Later is null));
        }

        for (int i = 0; i + 5 <= seen.Count; i++)
            Assert.Equal(5, seen.Skip(i).Take(5).Distinct().Count());
    }

    [Fact]
    public void FirstWinOfTheDay_BringsAnEvent()
    {
        var valley = NewValley();
        Assert.Null(valley.CurrentEvent);

        valley.FinishGame(GameKind.Memory, won: true);
        Assert.NotNull(valley.CurrentEvent);

        valley.ChooseOption(valley.CurrentEvent.Options.First(valley.CanChoose));
        valley.FinishGame(GameKind.Memory, won: true);
        Assert.Null(valley.CurrentEvent);
    }

    [Fact]
    public void Changes_AreWrittenWithTheirSigns()
    {
        Assert.Equal("tohum +4, sağlık -8", new Outcome("", Seeds: 4, Health: -8).Changes);
    }
}
