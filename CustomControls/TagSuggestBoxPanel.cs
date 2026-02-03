namespace LifeTracker.CustomControls;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Converters;
using Microsoft.Data.Sqlite;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Models;
using Services;

public sealed partial class TagSuggestBoxPanel : Control
{
	private const string NO_RESULTS_FOUND = "No results found";

	public ObservableCollection<Tag> DisplayedTags { get; } = [];
	
	private AutoSuggestBox? TagSuggestBox { get; set; }
	private TextBlock? TagSuggestBoxErrorBlock { get; set; }
	private ListView? TagListView { get; set; }

	private readonly ICategoryService CategoryService;
	private readonly ITagService TagService;
	
	public TagSuggestBoxPanel()
	{
		DefaultStyleKey = typeof(TagSuggestBoxPanel);
		
		if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService categoryService)
			throw new InvalidOperationException($"ICategoryService must be of type {nameof(ICategoryService)}");
		
		if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tagService)
			throw new InvalidOperationException($"ITagService must be of type {nameof(ITagService)}");
		
		CategoryService = categoryService;
		TagService = tagService;
	}

	~TagSuggestBoxPanel()
	{
		if (TagSuggestBox is null)
			return;

		TagSuggestBox.TextChanged -= TagAutoSuggestBox_OnTextChanged;
		TagSuggestBox.QuerySubmitted -= TagAutoSuggestBox_OnQuerySubmitted;
		TagSuggestBox.SuggestionChosen -= TagAutoSuggestBox_OnSuggestionChosen;
	}

	protected override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (TagSuggestBox is not null)
		{
			TagSuggestBox.TextChanged -= TagAutoSuggestBox_OnTextChanged;
			TagSuggestBox.QuerySubmitted -= TagAutoSuggestBox_OnQuerySubmitted;
			TagSuggestBox.SuggestionChosen -= TagAutoSuggestBox_OnSuggestionChosen;
		}
		
		if (GetTemplateChild(nameof(TagSuggestBoxErrorBlock)) is TextBlock errorBlock)
			TagSuggestBoxErrorBlock = errorBlock;

		if (GetTemplateChild(nameof(TagListView)) is ListView listView)
		{
			TagListView = listView;
			TagListView.ItemsSource = DisplayedTags;
		}

		if (GetTemplateChild(nameof(TagSuggestBox)) is not AutoSuggestBox tagSuggestBox)
			return;

		TagSuggestBox = tagSuggestBox;
		TagSuggestBox.TextChanged += TagAutoSuggestBox_OnTextChanged;
		TagSuggestBox.QuerySubmitted += TagAutoSuggestBox_OnQuerySubmitted;
		TagSuggestBox.SuggestionChosen += TagAutoSuggestBox_OnSuggestionChosen;
	}

	private async void TagAutoSuggestBox_OnTextChanged(AutoSuggestBox sender, 
		AutoSuggestBoxTextChangedEventArgs args)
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
				suitableItems.Add(NO_RESULTS_FOUND);
			else
				suitableItems.AddRange(databaseTags.Select(tag => tag.Name));

			sender.ItemsSource = suitableItems;
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private async void TagAutoSuggestBox_OnQuerySubmitted(AutoSuggestBox sender,
		AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		try
		{
			if (args.ChosenSuggestion is not null)
			{
				// User selected a suggestion from the AutoSuggestBox.
				if (args.ChosenSuggestion is not string chosenTag)
					return;

				if (chosenTag.Equals(NO_RESULTS_FOUND))
					return;

				await TryAddingTagQuery(chosenTag);
				if (TagSuggestBox is not null)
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
					if (TagSuggestBox is not null)
						TagSuggestBox.Text = string.Empty;
					sender.ItemsSource = new List<string>();
				}
				else
				{
					ShowTagSuggestionBoxQueryError();
				}
			}
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}
	
	[SuppressMessage("ReSharper", "MemberCanBeMadeStatic.Local")]
	private void TagAutoSuggestBox_OnSuggestionChosen(AutoSuggestBox sender, 
		AutoSuggestBoxSuggestionChosenEventArgs args)
	{
		var tag = args.SelectedItem as string;
		sender.Text = tag;
	}

	private async Task TryAddingTagQuery(string query)
	{
		try
		{
			var contained = DisplayedTags.FirstOrDefault(tag => tag.Name.Equals(query, StringComparison.CurrentCultureIgnoreCase));
			if (contained is not null)
				return;

			var colorConverter = new ColorConverter();
			var tag = await TagService.GetTagAsync(query);
			if (tag.CategoryID is not null)
			{
				var category = await CategoryService.GetItemAsync((int) tag.CategoryID);
				if (colorConverter.Convert(category.Color, typeof(SolidColorBrush), null, null) is SolidColorBrush
				    colorObj)
					tag.CategoryColor = colorObj.Color;
			}

			DisplayedTags.Add(tag);
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void ShowTagSuggestionBoxQueryError()
	{
		if (TagSuggestBoxErrorBlock is not null)
			TagSuggestBoxErrorBlock.Opacity = 100.0;
	}

	private void HideTagSuggestionBoxQueryError()
	{
		if (TagSuggestBoxErrorBlock is not null)
			TagSuggestBoxErrorBlock.Opacity = 0.0;
	}
	
}
