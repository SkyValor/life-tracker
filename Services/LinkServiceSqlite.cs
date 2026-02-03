namespace LifeTracker.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Models;
using Newtonsoft.Json;

public interface ILinkService
{
    Task<IList<Link>> GetLinksAsync();
    Task<IList<Link>> GetLinksWithAnyTagsAsync(IList<int> tagIDs);
    Task<Link> GetLinkAsync(int id);
    Task<bool> CreateLinkAsync(Link link);
    Task<bool> UpdateLinkAsync(int id, Link link);
    Task<bool> DeleteLinkAsync(int id);
    Task<bool> LinkExistsWithUrlAsync(string url);
}

public class LinkServiceSqlite : ILinkService
{
	private readonly SqliteConnection Connection = new(App.Current.ConnectionString);
    private readonly Link DefaultLink = new() { ID = -1 };

    public LinkServiceSqlite()
    {
        Connection.Open();
    }

    ~LinkServiceSqlite()
    {
        Connection.Close();
    }

    public async Task<IList<Link>> GetLinksAsync()
    {
        var links = new List<Link>();
        const string query = "SELECT * FROM Link";
        await using var command = new SqliteCommand(query, Connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var dto = LinkMapper.SqliteToDto(reader);
            if (dto is not null)
                links.Add(dto);
        }

        return links;
    }

    public async Task<IList<Link>> GetLinksWithAnyTagsAsync(IList<int> tagIDs)
    {
        var links = new List<Link>();
        const string query = "SELECT * FROM Link";
        await using var command = new SqliteCommand(query, Connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var dto = LinkMapper.SqliteToDto(reader);
            if (dto is null)
                continue;

            if (dto.TagIDs.Any(tagIDs.Contains))
                links.Add(dto);
        }

        return links;
    }

    public async Task<Link> GetLinkAsync(int id)
    {
        const string query = "SELECT * FROM Link WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();
        if (reader.HasRows)
        {
            await reader.ReadAsync();
            var dto =  LinkMapper.SqliteToDto(reader);
            return dto ?? DefaultLink;
        }
        
        return DefaultLink;
    }

    public async Task<bool> CreateLinkAsync(Link link)
    {
        var linkIdsJSON = JsonConvert.SerializeObject(link.TagIDs);
        var creationDate = DateOnly.FromDateTime(DateTime.Today.ToLocalTime()).ToString("yyyy-MM-dd");
        const string query = """
                             INSERT INTO Link (url, title, description, thumbnail, tag_ids, created_at)
                             VALUES (@url, @title, @description, @thumbnail, @tag_ids, @created_at);
                             """;
        await using var command = new  SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@url", link.Url);
        command.Parameters.AddWithValue("@title", link.Title);
        command.Parameters.AddWithValue("@description", link.Description);
        command.Parameters.AddWithValue("@thumbnail", link.ThumbnailName);
        command.Parameters.AddWithValue("@tag_ids", linkIdsJSON);
        command.Parameters.AddWithValue("@created_at", creationDate);
        var rowsChanged = await command.ExecuteNonQueryAsync();
        return rowsChanged > 0;
    }

    public async Task<bool> UpdateLinkAsync(int id, Link link)
    {
        var linkIdsJSON = JsonConvert.SerializeObject(link.TagIDs);
        const string query = """
                             UPDATE Link SET url = @url, title = @title, description = @description, 
                                             thumbnail = @thumbnail, tag_ids = @tag_ids
                             WHERE id = @id
                             """;
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@url", link.Url);
        command.Parameters.AddWithValue("@title", link.Title);
        command.Parameters.AddWithValue("@description", link.Description);
        command.Parameters.AddWithValue("@thumbnail", link.ThumbnailName);
        command.Parameters.AddWithValue("@tag_ids", linkIdsJSON);
        var rowsChanged = await command.ExecuteNonQueryAsync();
        return rowsChanged > 0;
    }

    public async Task<bool> DeleteLinkAsync(int id)
    {
        const string query = "DELETE FROM Link WHERE id = @id";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@id", id);
        var rowsDeleted = await command.ExecuteNonQueryAsync();
        return rowsDeleted > 0;
    }

    public async Task<bool> LinkExistsWithUrlAsync(string url)
    {
        const string query = "SELECT 1 FROM Link WHERE url = @url";
        await using var command = new SqliteCommand(query, Connection);
        command.Parameters.AddWithValue("@url", url);
        await using var reader = await command.ExecuteReaderAsync();
        return reader.HasRows;
    }
    
}
