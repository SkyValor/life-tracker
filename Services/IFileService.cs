namespace LifeTracker.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFileService<T>
{
    Task<IList<T>> GetItemsAsync();
    Task<T> GetItemAsync(string id);
    Task CreateItemAsync(T item);
    Task UpdateFileAsync(string id, T item);
    Task DeleteFileAsync(string id);
    Task<bool> FileExists(string id);
}
