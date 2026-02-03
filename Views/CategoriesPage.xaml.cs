namespace LifeTracker.Pages;

using System;
using System.Collections.ObjectModel;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Models;
using Services;
using Utils;
using Views;

public sealed partial class CategoriesPage
{
    private const string DELETE_MESSAGE_PROMPT = "Are you sure you want to delete the category with name '{0}'?";
    
    public ObservableCollection<Category> Categories { get; } = [];
    private readonly ICategoryService CategoryService;

    public CategoriesPage()
    {
        if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService categoryService)
            throw new InvalidOperationException("ICategoryService must be of type ICategoryService");
        
        CategoryService = categoryService;
        InitializeComponent();
        ReloadCategories();
    }

    private async void ReloadCategories()
    {
        try
        {
            Categories.Clear();
            foreach (var category in await CategoryService.GetItemsAsync())
                Categories.Add(category);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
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
            
            // TODO: Check if there is at least one Tag with a reference to this category.

            var category = Categories[index];
            var confirmed = await DialogUtils.ShowDeleteConfirmationDialog(
                XamlRoot, "Delete category", string.Format(DELETE_MESSAGE_PROMPT, category.Name));
            if (!confirmed)
                return;

            try
            {
                Console.WriteLine("User confirms deletion of category.");
                await CategoryService.DeleteFileAsync(category.ID);
                Categories.Remove(category);
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

	private void CategoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
        var selectedItem = CategoryList.SelectedItem;
        EditButton.IsEnabled = selectedItem != null;
        DeleteButton.IsEnabled = selectedItem != null;
    }
    
}
