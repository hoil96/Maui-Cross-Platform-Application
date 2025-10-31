using System.Collections.Generic;
using SQLite;

namespace Assessement2;

public class Database
{
    private readonly SQLiteAsyncConnection _connection;

    public Database()
    {
        
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string dbFullPath = Path.Combine(baseDir, "FarmData.db");

     

        // DB 
        _connection = new SQLiteAsyncConnection(dbFullPath);

        
        _connection.CreateTableAsync<Cow>().Wait();
        _connection.CreateTableAsync<Sheep>().Wait();
    }

    public async Task<List<Farm>> ReadItemsAsync()
    {
        var stores = new List<Farm>();

        var lst1 = await _connection.Table<Cow>().ToListAsync();
        stores.AddRange(lst1);

        var lst2 = await _connection.Table<Sheep>().ToListAsync();
        stores.AddRange(lst2);

        return stores;
    }

    public async Task InsertCowAsync(Cow cow)
    {
        await _connection.InsertAsync(cow);
    }

    public async Task InsertSheepAsync(Sheep sheep)
    {
        await _connection.InsertAsync(sheep);
    }

    public async Task UpdateCowAsync(Cow cow)
    {
        await _connection.UpdateAsync(cow);
    }

    public async Task UpdateSheepAsync(Sheep sheep)
    {
        await _connection.UpdateAsync(sheep);
    }

    public async Task DeleteItemAsync(Farm farm)
    {
        await _connection.DeleteAsync(farm);
    }
}


