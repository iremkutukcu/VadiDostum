namespace VadiDostum.Models;

/// <summary>What a decision says about the pet. Every option belongs to one of these.</summary>
public enum Trait { Kind, Brave, Clever }

/// <summary>What happens after a decision. Later is the code of an event that comes some days after it.</summary>
public record Outcome(string Text, int Seeds = 0, int Energy = 0, int Happiness = 0, int Health = 0,
    string? Later = null, int Days = 0)
{
    /// <summary>The changes as text, for example "tohum +4, sağlık -8".</summary>
    public string Changes => string.Join(", ",
        new[] { ("tohum", Seeds), ("enerji", Energy), ("mutluluk", Happiness), ("sağlık", Health) }
            .Where(change => change.Item2 != 0)
            .Select(change => $"{change.Item1} {change.Item2:+0;-0}"));
}

/// <summary>
/// One answer to an event. The price is paid at once. Risk is the chance (in percent) that
/// the bad outcome happens instead of the good one.
/// </summary>
public record EventOption(string Text, Trait Trait, Outcome Good,
    int SeedPrice = 0, int EnergyPrice = 0, int Risk = 0, Outcome? Bad = null)
{
    public string PriceText => (SeedPrice, EnergyPrice) switch
    {
        (0, 0) => "bedava",
        (_, 0) => $"{SeedPrice} tohum",
        (0, _) => $"{EnergyPrice} enerji",
        _ => $"{SeedPrice} tohum, {EnergyPrice} enerji"
    };
}

/// <summary>A small story with choices. A follow-up only comes as the result of an earlier decision.</summary>
public record ValleyEvent(string Code, string Image, string Title, string Text, List<EventOption> Options,
    bool IsFollowUp = false);
