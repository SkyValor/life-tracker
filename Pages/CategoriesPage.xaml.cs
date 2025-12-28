namespace LifeTracker.Pages;

using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Dialogs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Models;
using Services;
using Views;

public sealed partial class CategoriesPage : Page
{
    public ObservableCollection<Category> Categories { get; } = [];
    private readonly CategoryService categoryService = new();

    public CategoriesPage()
    {
        InitializeComponent();
        ReloadCategories();
    }

    private async void ReloadCategories()
    {
        try
        {
            Categories.Clear();
            foreach (var category in await categoryService.GetItemsAsync())
                Categories.Add(category);
        }
        catch (Exception) { /* ignored */ }
    }

	private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(CategoryEditView));
    }

	private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        var index = CategoryList.SelectedIndex;
        if (index < 0)
        {
            // No item is selected
            Console.WriteLine("The edit button should not be enabled.");
            return;
        }
        
        // Get the selected item and navigate to edit screen.
        var category = Categories[index];
        Frame.Navigate(typeof(CategoryEditView), category);
    }
    
    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var index = CategoryList.SelectedIndex;
            if (index < 0)
            {
                // No item is selected.
                Console.WriteLine("The delete button should not be enabled.");
                return;
            }

            var category = Categories[index];
            var confirmed = await ShowDeleteConfirmationDialog(category.Name);
            if (!confirmed) 
                return;
            
            Console.WriteLine("User confirms deletion of category.");
            await categoryService.DeleteFileAsync(category.ID.ToString());
            ReloadCategories();
        }
        catch (Exception) { /* ignored */ }
    }

    private async Task<bool> ShowDeleteConfirmationDialog(string categoryName)
    {
        var content = new MessageDialogueContent();
        content.SetMessage($"Are you sure you want to delete the category with name '{categoryName}'?");

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = "Delete Category",
            IsPrimaryButtonEnabled = true,
            PrimaryButtonText = "Yes",
            CloseButtonText = "No",
            DefaultButton = ContentDialogButton.Primary,
            Content = content
        };
        
        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }

	private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
        var selectedItem = CategoryList.SelectedItem;
        EditButton.IsEnabled = selectedItem != null;
        DeleteButton.IsEnabled = selectedItem != null;
    }
    
}
