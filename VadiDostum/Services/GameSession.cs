using VadiDostum.Models;

namespace VadiDostum.Services;

/// <summary>
/// Holds the open game. All pages share the same session, so they all see the same valley.
/// </summary>
public class GameSession
{
    private readonly IValleyStore _store;
    private readonly SemaphoreSlim _saveGate = new(1, 1);

    public GameSession(IValleyStore store)
    {
        _store = store;
    }

    public Valley? Valley { get; private set; }

    /// <summary>The last sentence of the pet. The valley page shows it.</summary>
    public string Message { get; set; } = "";

    /// <summary>Returns true if there was a saved game.</summary>
    public async Task<bool> LoadAsync()
    {
        Valley = await _store.LoadAsync();
        Message = Valley is null ? "" : $"Tekrar hoş geldin! Ben {Valley.Pet.Name}.";
        return Valley is not null;
    }

    public async Task StartNewAsync(string name, string species)
    {
        var valley = Valley.CreateNew(name, species);
        await _store.SaveAsync(valley);
        Valley = valley;
        Message = "Vadi çok kirlenmiş. Çöplere dokun, toplayalım!";
    }

    /// <summary>Fast taps can ask for many saves. The gate runs them one after the other.</summary>
    public async Task SaveAsync()
    {
        await _saveGate.WaitAsync();
        try
        {
            if (Valley is not null) await _store.SaveAsync(Valley);
        }
        finally
        {
            _saveGate.Release();
        }
    }

    public async Task DeleteAsync()
    {
        await _store.DeleteAsync();
        Valley = null;
        Message = "";
    }
}
