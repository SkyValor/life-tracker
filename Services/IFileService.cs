namespace LifeTracker.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFileService<T>
{
    Task<IList<T>> GetItemsAsync();
    Task<T> GetItemAsync(int id);
    Task CreateItemAsync(T item);
    Task UpdateFileAsync(int id, T item);
    Task DeleteFileAsync(int id);
    Task<bool> FileExists(int id);
}
