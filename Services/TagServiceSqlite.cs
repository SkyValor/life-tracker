namespace LifeTracker.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Models;

public interface ITagService
{
    Task<IList<Tag>> GetTagsAsync();
    Task<IList<Tag>> GetTagNamesForSearchAsync(string search);
    Task<Tag> GetTagAsync(int id);
    Task<Tag> GetTagAsync(string name);
    Task CreateTagAsync(Tag item);
    Task UpdateTagAsync(int id, Tag item);
    Task DeleteTagAsync(int id);
    Task<bool> TagWithNameExistsAsync(string name);
}

public class TagServiceSqlite : ITagService
{
    private readonly SqliteConnection Connection = new(App.Current.ConnectionString);
    private readonly Tag DefaultTag = new() { ID = -1 };

    public TagServiceSqlite()
    {
        Connection.Open();
    }

    ~TagServiceSqlite()
    {
        Connection.Close();
    }

    public async Task<IList<Tag>> GetTagsAsync()
    {
        var tags = new List<Tag>();
        const string query = "SELECT * FROM Tag";
        await using var command = new SqliteCommand(query, Connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tags.Add(new Tag
            {
                ID = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                CategoryID = reader.GetInt32(3)
            });
        }

        return tags;
    }

    public async Task<IList<Tag>> GetTagNamesForSearchAsync(string search)
    {
        // Separate each word
        var tokens = search.Split(' ');
        var searchParam = tokens.Aggregate("%", (current, token) => current + token + "%");

        var tags = new List<Tag>();
        const string query = "SELECT id, name FROM Tag WHERE name LIKE @search";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@search", searchParam);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            Console.WriteLine((string) reader["name"]);
            tags.Add(new Tag
            {
                ID = Convert.ToInt32(reader["id"]),
                Name = (string) reader["name"]
            });
        }

        return tags;
    }

    public async Task<Tag> GetTagAsync(int id)
    {
        const string query = "SELECT * FROM Tag WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
            return DefaultTag;

        await reader.ReadAsync();
        var tag = new Tag
        {
            ID = Convert.ToInt32(reader["id"]),
            Name = (string) reader["name"],
        };
        
        if (reader["description"] is not DBNull)
            tag.Description = (string) reader["description"];
        
        if (reader["category_id"] is not DBNull)
            tag.CategoryID = Convert.ToInt32(reader["category_id"]);

        return tag;
    }

    public async Task<Tag> GetTagAsync(string name)
    {
        const string query = "SELECT * FROM Tag WHERE name = @name";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", name);
        await using var reader = await command.ExecuteReaderAsync();
        if (!reader.HasRows)
            return DefaultTag;
        
        await reader.ReadAsync();
        var tag = new Tag
        {
            ID = Convert.ToInt32(reader["id"]),
            Name = (string) reader["name"],
        };
        
        if (reader["description"] is not DBNull)
            tag.Description = (string) reader["description"];
        
        if (reader["category_id"] is not DBNull)
            tag.CategoryID = Convert.ToInt32(reader["category_id"]);

        return tag;
    }

    public async Task CreateTagAsync(Tag item)
    {
        const string query = """
                             INSERT INTO Tag (name, description, category_id) 
                             VALUES (@name, @description, @category_id)
                             """;
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@description", item.Description);
        command.Parameters.AddWithValue("@category_id", item.CategoryID);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateTagAsync(int id, Tag item)
    {
        const string query = """
                             UPDATE Tag
                             SET name = @name, description = @description, category_id = @category_id
                             WHERE id = @id;
                             """;
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", item.Name);
        command.Parameters.AddWithValue("@description", item.Description);
        command.Parameters.AddWithValue("@category_id", item.CategoryID);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteTagAsync(int id)
    {
        const string query = "DELETE FROM Tag WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> TagWithNameExistsAsync(string name)
    {
        const string query = "SELECT 1 FROM Tag WHERE name = @name";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@name", name);
        var reader = await command.ExecuteReaderAsync();
        return reader.HasRows;
    }
    
}
