using SQLite;
using VadiDostum.Models;

namespace VadiDostum.Services;

public class SqliteValleyStore : IValleyStore
{
    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteValleyStore(string databasePath)
    {
        _databasePath = databasePath;
    }

    /// <summary>Opens the database once, the first time it is needed.</summary>
    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;

        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;

            var connection = new SQLiteAsyncConnection(_databasePath);
            await connection.CreateTableAsync<Pet>();
            await connection.CreateTableAsync<Plant>();
            await connection.CreateTableAsync<TrashPiece>();
            await connection.CreateTableAsync<Neighbour>();
            await connection.CreateTableAsync<BasketItem>();
            await connection.CreateTableAsync<OwnedFurniture>();
            await connection.CreateTableAsync<DiaryEntry>();
            await connection.CreateTableAsync<Promise>();
            _connection = connection;
            return connection;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Valley?> LoadAsync()
    {
        var connection = await ConnectAsync();
        var pet = await connection.Table<Pet>().FirstOrDefaultAsync();
        if (pet is null) return null;

        return new Valley(
            pet,
            await connection.Table<Plant>().ToListAsync(),
            await connection.Table<TrashPiece>().ToListAsync(),
            await connection.Table<Neighbour>().ToListAsync(),
            await connection.Table<BasketItem>().ToListAsync(),
            await connection.Table<OwnedFurniture>().ToListAsync(),
            await connection.Table<DiaryEntry>().OrderBy(d => d.Number).ToListAsync(),
            await connection.Table<Promise>().ToListAsync());
    }

    /// <summary>Writes everything in one transaction: either all of it is saved or none of it.</summary>
    public async Task SaveAsync(Valley valley)
    {
        // Copy the lists first: the player can change them while the database is writing.
        var plants = valley.Plants.ToList();
        var trash = valley.Trash.ToList();
        var neighbours = valley.Neighbours.ToList();
        var basket = valley.Basket.ToList();
        var furniture = valley.Furniture.ToList();
        var diary = valley.Diary.ToList();
        var promises = valley.Promises.ToList();

        var connection = await ConnectAsync();
        await connection.RunInTransactionAsync(db =>
        {
            Clear(db);
            db.Insert(valley.Pet);
            db.InsertAll(plants, runInTransaction: false);
            db.InsertAll(trash, runInTransaction: false);
            db.InsertAll(neighbours, runInTransaction: false);
            db.InsertAll(basket, runInTransaction: false);
            db.InsertAll(furniture, runInTransaction: false);
            db.InsertAll(diary, runInTransaction: false);
            db.InsertAll(promises, runInTransaction: false);
        });
    }

    public async Task DeleteAsync()
    {
        var connection = await ConnectAsync();
        await connection.RunInTransactionAsync(Clear);
    }

    private static void Clear(SQLiteConnection db)
    {
        db.DeleteAll<Pet>();
        db.DeleteAll<Plant>();
        db.DeleteAll<TrashPiece>();
        db.DeleteAll<Neighbour>();
        db.DeleteAll<BasketItem>();
        db.DeleteAll<OwnedFurniture>();
        db.DeleteAll<DiaryEntry>();
        db.DeleteAll<Promise>();
    }
}
