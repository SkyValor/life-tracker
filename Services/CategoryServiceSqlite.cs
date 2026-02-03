namespace LifeTracker.Services;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Models;

public interface ICategoryService : IFileService<Category>
{
    Task<bool> FileExistsWithName(string name);
}

public class CategoryServiceSqlite : ICategoryService
{
    private readonly SqliteConnection Connection = new(App.Current.ConnectionString);
    private readonly Category DefaultCategory = new() { ID = -1 };

    public CategoryServiceSqlite()
    {
        Connection.Open();
    }
    
    ~CategoryServiceSqlite()
    {
        Connection.Close();
    }
    
    public async Task<IList<Category>> GetItemsAsync()
    {
        var categories = new List<Category>();
        const string query = "SELECT * FROM Category";
        await using var command = new SqliteCommand(query, Connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (reader.Read())
        {
            categories.Add(new Category
            {
                ID = reader.GetInt32(0),
                Name = reader.GetString(1),
                Color = reader.GetString(2)
            });
        }

        return categories;
    }

    public async Task<Category> GetItemAsync(int id)
    {
        const string query = "SELECT * FROM Category WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
            return DefaultCategory;
            
        reader.Read();
        return new Category
        {
            ID = reader.GetInt32(0),
            Name = reader.GetString(1),
            Color = reader.GetString(2)
        };
    }

    public async Task CreateItemAsync(Category item)
    {
        const string query = "INSERT INTO Category (name, color) VALUES (@name, @color)";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@color", item.Color);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateFileAsync(int id, Category item)
    {
        Console.WriteLine($"UpdateFileAsync category with id '{id}' name to '{item.Name}'");
        const string query = "UPDATE Category SET name = @name, color = @color WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@color", item.Color);
        command.Parameters.AddWithValue("@id", id);
        var rows = await command.ExecuteNonQueryAsync();
        Console.WriteLine("Rows: " + rows);
    }

    public async Task DeleteFileAsync(int id)
    {
        const string query = "DELETE FROM Category WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> FileExists(int id)
    {
        const string query = "SELECT 1 FROM Category WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        var reader = await command.ExecuteReaderAsync();
        return reader.HasRows;
    }

    public async Task<bool> FileExistsWithName(string name)
    {
        const string query = "SELECT 1 FROM Category WHERE name = @name";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", name);
        var reader = await command.ExecuteReaderAsync();
        return reader.HasRows;
    }
    
}
