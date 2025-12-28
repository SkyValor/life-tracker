using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Windows.Storage;

namespace LifeTracker.Models
{
    public class AllNotes
    {
        public ObservableCollection<Note> Notes { get; set; } = [];

        public AllNotes()
        {
            LoadNotes();
        }

		public async void LoadNotes()
        {
            Notes.Clear();
            // Get the folder where the notes are stored.
            var storageFolder = ApplicationData.Current.LocalFolder;
            await GetFilesInFolderAsync(storageFolder);
        }

        private async Task GetFilesInFolderAsync(StorageFolder folder)
        {
            // Each StorageItem can be either a folder or a file.
            IReadOnlyList<IStorageItem> storageItems = await folder.GetItemsAsync();
            foreach (var item in storageItems)
            {
                if (item.IsOfType(StorageItemTypes.Folder))
                {
                    // Recursively get items from subfolders.
                    await GetFilesInFolderAsync((StorageFolder) item);
                }
                else if (item.IsOfType(StorageItemTypes.File))
                {
                    var file = (StorageFile) item;
                    var note = new Note()
                    {
                        FileName = file.Name,
                        Text = await FileIO.ReadTextAsync(file),
                        Date = file.DateCreated.DateTime
                    };
                    Notes.Add(note);
                }
            }
        }

	}
}
