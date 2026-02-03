namespace LifeTracker.Pages;

using System;
using System.Collections.ObjectModel;
using Converters;
using Microsoft.Data.Sqlite;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Models;
using Services;
using Utils;
using Views;

public sealed partial class TagsPage
{
	private const string DELETE_MESSAGE_PROMPT = "Are you sure you want to delete the tag with name '{0}'?";
	
	public ObservableCollection<Tag> Tags { get; } = [];
	private readonly ICategoryService CategoryService;
	private readonly ITagService TagService;

	public TagsPage()
	{
		if (App.Current.Services.GetService(typeof(ICategoryService)) is not  ICategoryService categoryService)
			throw new InvalidOperationException("CategoryService must be of type ICategoryService");
		
		if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tagService)
			throw new InvalidOperationException("TagService must be of type ITagService");
		
		CategoryService = categoryService;
		TagService = tagService;
		InitializeComponent();
		ReloadTags();
	}

	private async void ReloadTags()
	{
		try
		{
			Tags.Clear();
			var colorConverter = new ColorConverter();
			foreach (var tag in await TagService.GetTagsAsync())
			{
				if (tag.CategoryID is not null)
				{
					var category = await CategoryService.GetItemAsync((int) tag.CategoryID);
					var converted = colorConverter.Convert(category.Color, typeof(SolidColorBrush), null, null);
					if (converted is not SolidColorBrush brush)
						throw new InvalidOperationException();

					tag.CategoryColor = brush.Color;
				}
				else
				{
					tag.CategoryColor = Colors.LightGray;
				}
				
				Tags.Add(tag);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void CreateTagButton_Click(object sender, RoutedEventArgs e)
	{
		Frame.Navigate(typeof(TagEditView));
	}

	private void EditButton_Click(object sender, RoutedEventArgs e)
	{
		var index = TagList.SelectedIndex;
		if (index < 0)
		{
			// No item is selected
			Console.WriteLine("WARNING: The edit button should not be enabled when no item is selected.");
			return;
		}
		
		// Get the selected item and navigate to edit screen.
		var tag = Tags[index];
		Frame.Navigate(typeof(TagEditView), tag);
	}

	private async void DeleteButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			var index = TagList.SelectedIndex;
			if (index < 0)
			{
				// No item is selected.
				Console.WriteLine("WARNING: The delete button should not be enabled when no item is selected.");
				return;
			}

			// TODO: Check if there is at least one Tag with a reference to this tag.

			var tag = Tags[index];
			var confirmed = await DialogUtils.ShowDeleteConfirmationDialog(
				XamlRoot, title: "Delete tag", contentMessage: string.Format(DELETE_MESSAGE_PROMPT, tag.Name));
			if (!confirmed)
				return;

			try
			{
				Console.WriteLine($"User confirms deletion of tag '{tag.Name}'.");
				await TagService.DeleteTagAsync(tag.ID);
				Tags.Remove(tag);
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

	private void TagList_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		var selectedItem = TagList.SelectedItem;
		EditButton.IsEnabled = selectedItem != null;
		DeleteButton.IsEnabled = selectedItem != null;
	}
	
}
