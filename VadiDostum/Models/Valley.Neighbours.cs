using VadiDostum.Services;

namespace VadiDostum.Models;

/// <summary>The neighbours: their requests and the friendship with them.</summary>
public partial class Valley
{
    public const int RequestReward = 6;

    /// <summary>Each morning one neighbour without a request asks for something.</summary>
    private void AskForHelp()
    {
        var free = Neighbours.Where(n => n.Request < 0).ToList();
        if (free.Count == 0) return;

        // Only ask for things the player can do.
        var possible = Catalog.Requests.Where(CanBeDone).ToList();
        var request = possible[_random.Next(possible.Count)];

        var neighbour = free[_random.Next(free.Count)];
        neighbour.Request = Catalog.Requests.IndexOf(request);
        neighbour.IsRequestDone = false;
    }

    private bool CanBeDone(NeighbourRequest request) => request.Kind switch
    {
        RequestKind.Tea => Catalog.Teas.First(t => t.Code == request.Target).Ingredients.All(HasPlant),
        RequestKind.Water => HasPlant(request.Target),
        _ => true
    };

    private bool HasPlant(string code) => Plants.Any(p => p.Code == code);

    /// <summary>Called after a tea, a watering or a won game.</summary>
    private void CompleteRequests(RequestKind kind, string target)
    {
        foreach (var neighbour in Neighbours.Where(n => n.Request >= 0))
        {
            var request = Catalog.Requests[neighbour.Request];
            if (request.Kind == kind && request.Target == target) neighbour.IsRequestDone = true;
        }
    }

    /// <summary>A neighbour says hello, tells the request, or says thank you.</summary>
    public string TalkTo(string animalCode)
    {
        var neighbour = Neighbours.First(n => n.Code == animalCode);
        var animal = Catalog.Animal(animalCode);

        if (neighbour.Request < 0) return $"{animal.Nickname}: {animal.Greeting}";
        if (!neighbour.IsRequestDone) return $"{animal.Nickname}: {Catalog.Requests[neighbour.Request].Text}";

        neighbour.Request = -1;
        neighbour.IsRequestDone = false;
        neighbour.Friendship = Math.Min(Neighbour.BestFriendship, neighbour.Friendship + 1);
        return Change($"{animal.Nickname}: Çok teşekkür ederim! Bu {RequestReward} tohum senin.",
            seeds: RequestReward, happiness: 5, experience: 8);
    }
}
