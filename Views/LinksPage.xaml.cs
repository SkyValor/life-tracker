namespace LifeTracker.Pages;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Converters;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Models;
using Services;
using Utils;
using Views;

[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public sealed partial class LinksPage
{
	public ObservableCollection<Link> LinksOnDisplay { get; } = [];
	public ObservableCollection<Tag> TagListViewItems { get; } = [];
	private readonly ICategoryService CategoryService;
	private readonly ILinkService LinkService;
	private readonly ITagService TagService;
	
    public LinksPage()
    {
	    if (App.Current.Services.GetService(typeof(ILinkService)) is not ILinkService service)
		    throw new InvalidOperationException($"ILinkService must be of type {typeof(ILinkService)}");

	    if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tagService)
		    throw new InvalidOperationException($"ITagService must be of type {typeof(ITagService)}");
	    
	    if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService categoryService)
		    throw new InvalidOperationException($"ICategoryService must be of type {typeof(ICategoryService)}");

	    CategoryService = categoryService;
	    TagService = tagService;
	    LinkService = service;
        InitializeComponent();
    }

    private void AddLinkButton_Click(object sender, RoutedEventArgs e)
    {
		Frame.Navigate(typeof(LinkEditView));
    }

    private void EditLinkButton_Click(object sender, RoutedEventArgs e)
    {
	    if (LinkItemsView.SelectedItem is Link link)
		    Frame.Navigate(typeof(LinkEditView), link);
    }

    private async void DeleteLinkButton_Click(object sender, RoutedEventArgs e)
    {
		try
		{
			if (LinkItemsView.SelectedItem is not Link item)
			{
				// No item is selected.
				Console.WriteLine("WARNING: The delete button should not be enabled when no item is selected.");
				return;
			}

			var confirmed = await DialogUtils.ShowDeleteConfirmationDialog(
				XamlRoot,
				title: "Delete link",
				contentMessage: $"Are you sure you want to delete the link with name '{item.Title}'");

			if (!confirmed)
				return;

			var deleted = await LinkService.DeleteLinkAsync(item.ID);
			if (deleted)
				LinksOnDisplay.Remove(item);
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
    }

	private async void TagAutoSuggestBox_OnTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		try
		{
			if (args.Reason is not AutoSuggestionBoxTextChangeReason.UserInput)
				return;

			if (string.IsNullOrEmpty(sender.Text))
			{
				sender.ItemsSource = new List<string>();
				return;
			}

			var suitableItems = new List<string>();
			var databaseTags = await TagService.GetTagNamesForSearchAsync(sender.Text.ToLower());
			if (databaseTags.Count == 0)
				suitableItems.Add("No results found");
			else
				suitableItems.AddRange(databaseTags.Select(tag => tag.Name));

			sender.ItemsSource = suitableItems;
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}
	
	private async void TagSuggestBox_OnQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		try
		{
			if (args.ChosenSuggestion is not null)
			{
				// User selected a suggestion from the AutoSuggestBox.
				if (args.ChosenSuggestion is not string chosenTag)
					return;

				if (chosenTag.Equals("No results found"))
					return;

				await TryAddingTagQuery(chosenTag);
				TagSuggestBox.Text = string.Empty;
				sender.ItemsSource = new List<string>();
			}
			else
			{
				// User confirmed the text from the AutoSuggestBox.
				var query = args.QueryText.ToLower();
				var tagNameIsValid = await TagService.TagWithNameExistsAsync(query);
				if (tagNameIsValid)
				{
					await TryAddingTagQuery(query);
					TagSuggestBox.Text = string.Empty;
					sender.ItemsSource = new List<string>();
				}
				// else
				// {
				// 	ShowTagSuggestionBoxQueryError();
				// }
			}
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private async Task TryAddingTagQuery(string query)
	{
		try
		{
			var contained = TagListViewItems.FirstOrDefault(tag => tag.Name.Equals(query, StringComparison.CurrentCultureIgnoreCase));
			if (contained is not null)
				return;

			var colorConverter = new ColorConverter();
			var tag = await TagService.GetTagAsync(query);
			if (tag.CategoryID is not null)
			{
				var category = await CategoryService.GetItemAsync((int) tag.CategoryID);
				if (colorConverter.Convert(category.Color, typeof(SolidColorBrush), null, null) is SolidColorBrush colorObj)
					tag.CategoryColor = colorObj.Color;
			}

			TagListViewItems.Add(tag);
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	[SuppressMessage("Performance", "CA1822:Mark members as static")]
	private void TagSuggestBox_OnSuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
	{
		var tag = args.SelectedItem as string;
		sender.Text = tag;
	}

	private void TagRemoveButton_Click(object sender, RoutedEventArgs e)
	{
		var tagName = GetTagNameFromSiblingElement(sender);
		
		// Try removing the tag item from ListView's items, using tag.name.
		var toRemove = TagListViewItems.FirstOrDefault(tag => tag.Name.Equals(tagName, StringComparison.CurrentCultureIgnoreCase));
		if (toRemove is not null)
			TagListViewItems.Remove(toRemove);
	}

	private static string GetTagNameFromSiblingElement(object sender)
	{
		if (sender is not Button button || VisualTreeHelper.GetParent(button) is not FrameworkElement parent)
			return string.Empty;

		var tagName = string.Empty;
		for (int index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
		{
			if (VisualTreeHelper.GetChild(parent, index) is not TextBlock textBlock)
				continue;

			tagName = textBlock.Text;
			break;
		}

		return tagName;
	}

	private void LinkItemsView_OnSelectionChanged(ItemsView sender, ItemsViewSelectionChangedEventArgs args)
	{
		if (sender.SelectedItem is Link)
		{
			EditButton.IsEnabled = true;
			DeleteButton.IsEnabled = true;
		}
		else
		{
			EditButton.IsEnabled = false;
			DeleteButton.IsEnabled = false;
		}
	}

	private async void SearchButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			SearchButton.IsEnabled = false;

			LinksOnDisplay.Clear();
			var tagsIDs = TagListViewItems.Select(item => item.ID).ToList();
			var links = tagsIDs.Count == 0
				? await LinkService.GetLinksAsync()
				: await LinkService.GetLinksWithAnyTagsAsync(tagsIDs);
			foreach (var link in links)
			{
				LinksOnDisplay.Add(link);
			}
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			SearchButton.IsEnabled = true;
		}
		finally
		{
			SearchButton.IsEnabled = true;
		}
	}
}
