namespace LifeTracker.Models;

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

public static class LinkMapper
{
    public static Link? SqliteToDto(SqliteDataReader reader)
    {
        try
        {
            var link = new Link
            {
                ID = Convert.ToInt32(reader["id"]),
                Url = (string) reader["url"],
                Title = (string) reader["title"],
            };
            
            if (reader["description"] is not DBNull)
                link.Description = (string) reader["description"];
            
            if (reader["thumbnail"] is not DBNull)
                link.ThumbnailName = (string) reader["thumbnail"];

            if (reader["tag_ids"] is not DBNull)
            {
                var json = (string) reader["tag_ids"];
                var ids = JsonConvert.DeserializeObject<IEnumerable<int>>(json);
                link.TagIDs = ids ?? [];
            }

            var databaseDate = (string) reader["created_at"];
            if (DateOnly.TryParseExact(databaseDate, "yyyy-MM-dd", out DateOnly date))
                link.CreatedAt = date;

            return link;
        }
        catch (SqliteException ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }
    
}
