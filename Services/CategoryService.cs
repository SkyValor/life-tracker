namespace LifeTracker.Services;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Models;

public interface ICategoryService : IFileService<Category>;

public class CategoryService : ICategoryService
{
    private readonly string FilePath;
    private readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly Category DefaultCategory = new();

    public CategoryService()
    {
        var path =  Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var subFolderPath = Path.Combine(path, "LifeTracker");
        FilePath = Path.Combine(subFolderPath, "category.json");
    }
    
    public async Task<IList<Category>> GetItemsAsync()
    {
        if (!File.Exists(FilePath))
        {
            await File.Create(FilePath).DisposeAsync();
            Console.WriteLine("Created the category.json file.");
        }
        
        await using FileStream openStream = File.OpenRead(FilePath);
        if (openStream.Length == 0)
        {
            Console.WriteLine("The JSON containing all categories is empty.");
            return new List<Category>();
        }
        
        var allCategories = await JsonSerializer.DeserializeAsync<List<Category>>(openStream, Options);
        return allCategories is not null ? allCategories : Array.Empty<Category>();
    }

    public async Task<Category> GetItemAsync(string id)
    {
        var guid = new Guid(id);
        var allCategories = await GetItemsAsync();
        foreach (var category in allCategories)
        {
            if (category.ID == guid)
                return category;
        }

        return DefaultCategory;
    }

    public async Task CreateItemAsync(Category item)
    {
        Console.WriteLine("CreateItemAsync");
        var allCategories = await GetItemsAsync();
        allCategories.Add(item);
        
        await using FileStream createStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(createStream, allCategories, Options);
    }

    public async Task UpdateFileAsync(string id, Category item)
    {
        Console.WriteLine("UpdateFileAsync");
        var guid = Guid.Parse(id);
        var allCategories = await GetItemsAsync();
        var category = allCategories.FirstOrDefault(cat => cat.ID == guid);
        if (category is null)
        {
            Console.WriteLine($"Category with ID '{id}' not found.");
            return;
        }
        
        category.Name = item.Name;
        category.Color = item.Color;
        await using FileStream updateStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(updateStream, allCategories, Options);
    }

    public async Task DeleteFileAsync(string id)
    {
        Console.WriteLine("DeleteFileAsync");
        var guid = Guid.Parse(id);
        var allCategories = await GetItemsAsync();
        var category = allCategories.FirstOrDefault(cat => cat.ID == guid);
        if (category is null)
        {
            Console.WriteLine($"Category with ID '{id}' not found.");
            return;
        }
        
        allCategories.Remove(category);
        await using FileStream deleteStream = File.Create(FilePath);
        await JsonSerializer.SerializeAsync(deleteStream, allCategories, Options);
    }

    public async Task<bool> FileExists(string id)
    {
        var guid = new Guid(id);
        return (await GetItemsAsync()).Any(category => category.ID == guid);
    }
    
}
