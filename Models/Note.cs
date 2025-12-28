using System;
using System.Threading.Tasks;
using Windows.Storage;

namespace LifeTracker.Models
{
    public class Note
    {
        private StorageFolder storageFolder = ApplicationData.Current.LocalFolder;
        public string FileName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;

        public Note() 
        {
            FileName = "notes" + DateTime.Now.ToBinary().ToString() + ".txt";
        }

        public async Task SaveAsync()
        {
            // Save the note to a file.
            var noteFile = (StorageFile) await storageFolder.TryGetItemAsync(FileName);
            if (noteFile is null)
            { 
                noteFile = await storageFolder.CreateFileAsync(FileName, CreationCollisionOption.ReplaceExisting);
            }
            await FileIO.WriteTextAsync(noteFile, Text);
        }

        public async Task DeleteAsync()
        {
            // Delete the note from the file system.
            var noteFile = (StorageFile) await storageFolder.TryGetItemAsync(FileName);
            if (noteFile is not null)
            {
                await noteFile.DeleteAsync();
            }
        }
    }
}
