using VadiDostum.Models;

namespace VadiDostum.Services;

/// <summary>Saves and loads the game. The rest of the app does not know it is SQLite.</summary>
public interface IValleyStore
{
    /// <summary>Returns the saved game, or null if there is none.</summary>
    Task<Valley?> LoadAsync();

    Task SaveAsync(Valley valley);

    Task DeleteAsync();
}
