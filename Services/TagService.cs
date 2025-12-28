namespace LifeTracker.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Models;

public interface ITagService : IFileService<Tag>;

public class TagService : ITagService
{
    private readonly string FilePath;
    private readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly Tag DefaultTag = new();

    public TagService()
    {
        var path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var subFolderPath = Path.Combine(path, "LifeTracker");
        FilePath = Path.Combine(subFolderPath, "tags.json");
    }

    public async Task<IList<Tag>> GetItemsAsync()
    {
        if (!File.Exists(FilePath))
        {
            await File.Create(FilePath).DisposeAsync();
            Console.WriteLine("Created the tags.json file.");
        }
        
        await using FileStream openStream = File.OpenRead(FilePath);
        if (openStream.Length == 0)
            return new List<Tag>();
        
        var allTags = await JsonSerializer.DeserializeAsync<List<Tag>>(openStream, Options);
        return allTags is not null ? allTags : Array.Empty<Tag>();
    }

    public async Task<Tag> GetItemAsync(string id)
    {
        var guid = new Guid(id);
        var allTags = await GetItemsAsync();
        foreach (var tag in allTags)
        {
            if (tag.ID == guid)
                return tag;
        }

        return DefaultTag;
    }

    public async Task CreateItemAsync(Tag item)
    {
        Console.WriteLine("CreateItemAsync");
        var allTags = await GetItemsAsync();
        allTags.Add(item);
        
        await using FileStream createStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(createStream, allTags, Options);
    }

    public async Task UpdateFileAsync(string id, Tag item)
    {
        Console.WriteLine("UpdateFileAsync");
        var guid = Guid.Parse(id);
        var allTags = await GetItemsAsync();
        var tag = allTags.FirstOrDefault(t => t.ID == guid);
        if (tag is null)
        {
            Console.WriteLine($"Tag with ID '{id}' not found.");
            return;
        }
        
        tag.CategoryID = item.CategoryID;
        tag.DisplayName = item.DisplayName;
        tag.InternalName = item.InternalName;
        await using FileStream updateStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(updateStream, allTags, Options);
    }

    public async Task DeleteFileAsync(string id)
    {
        Console.WriteLine("DeleteFileAsync");
        var guid = Guid.Parse(id);
        var allTags = await GetItemsAsync();
        var tag = allTags.FirstOrDefault(t => t.ID == guid);
        if (tag is null)
        {
            Console.WriteLine($"Tag with ID '{id}' not found.");
            return;
        }
        
        allTags.Remove(tag);
        await using FileStream deleteStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(deleteStream, allTags, Options);
    }

    public async Task<bool> FileExists(string id)
    {
        var guid = Guid.Parse(id);
        return (await GetItemsAsync()).Any(tag => tag.ID == guid);
    }
    
}
