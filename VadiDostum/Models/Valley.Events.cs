using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>The events: which one comes, what a decision changes, and the diary.</summary>
public partial class Valley
{
    private const int EventsToRemember = 8;
    private const int RiskPerBravery = 4;
    private const int LowestRisk = 5;

    public ValleyEvent? CurrentEvent => EventCatalog.Find(Pet.PendingEvent);

    /// <summary>A result of an old decision comes first. Otherwise a random event that was not seen lately.</summary>
    private void DrawEvent()
    {
        var due = Promises.Where(p => p.Day <= Pet.Day).OrderBy(p => p.Day).FirstOrDefault();
        if (due is not null)
        {
            Promises.Remove(due);
            Pet.PendingEvent = due.EventCode;
            return;
        }

        var seenLately = Diary.Where(d => d.EventCode != "").TakeLast(EventsToRemember).Select(d => d.EventCode);
        var possible = EventCatalog.All.Where(e => !e.IsFollowUp && !seenLately.Contains(e.Code)).ToList();
        Pet.PendingEvent = possible[_random.Next(possible.Count)].Code;
    }

    public bool CanChoose(EventOption option) =>
        Pet.Seeds >= option.SeedPrice && Pet.Energy >= option.EnergyPrice;

    /// <summary>A brave pet is luckier, but there is always some risk left.</summary>
    public int RiskOf(EventOption option) =>
        option.Risk == 0 ? 0 : Math.Max(LowestRisk, option.Risk - Pet.Bravery * RiskPerBravery);

    /// <summary>Pays the price, finds out what happens and writes it in the diary. Returns null if it is not possible.</summary>
    public Outcome? ChooseOption(EventOption option)
    {
        if (CurrentEvent is not { } current || !CanChoose(option)) return null;

        bool isBad = option.Bad is not null && _random.Next(100) < RiskOf(option);
        var outcome = isBad ? option.Bad! : option.Good;

        if (option.Trait == Trait.Kind) Pet.Kindness++;
        else if (option.Trait == Trait.Brave) Pet.Bravery++;
        else Pet.Cleverness++;

        // The same result is never waiting twice.
        if (outcome.Later is not null && Promises.All(p => p.EventCode != outcome.Later))
            Promises.Add(new Promise { Day = Pet.Day + outcome.Days, EventCode = outcome.Later });

        Pet.PendingEvent = "";
        WriteDiary($"{current.Title}: {option.Text}. {outcome.Text}", current.Code);
        Change("", outcome.Seeds - option.SeedPrice, outcome.Energy - option.EnergyPrice,
            outcome.Happiness, outcome.Health, experience: 5);
        return outcome;
    }

    private void WriteDiary(string text, string eventCode = "") =>
        Diary.Add(new DiaryEntry { Number = Diary.Count + 1, Day = Pet.Day, Text = text, EventCode = eventCode });
}
