namespace LifeTracker.Views;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Converters;
using HtmlAgilityPack;
using Microsoft.Data.Sqlite;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Modals;
using Models;
using Services;
using Utils;
using WinRT.Interop;

[System.Runtime.Versioning.SupportedOSPlatform("windows")]
public sealed partial class LinkEditView
{
	private enum ThumbnailType { Default, NotSaved, Saved }
	
	private const string NO_RESULTS_FOUND = "No results found";
	private const string URL_EMPTY = "URL cannot be empty";
	private const string URL_INVALID = "URL is not valid";
	private const string TITLE_EMPTY = "Title cannot be empty";
	
	public ObservableCollection<Tag> TagListViewItems { get; } = [];

	private readonly ICategoryService CategoryService;
	private readonly ILinkService LinkService;
	private readonly ITagService TagService;
	private readonly string[] MetadataAttributes = [ "og:image", "og:title", "og:description", "description" ];
	private readonly HtmlDecoder Decoder;
	private ThumbnailType thumbnailType = ThumbnailType.Default;
	private string thumbnailName = string.Empty;
	private string notSavedThumbnailPath = string.Empty;
	private Link? editingLink;
	
	public LinkEditView()
	{
		if (App.Current.Services.GetService(typeof(ILinkService)) is not ILinkService linkService)
			throw new InvalidOperationException("ILinkService must be of type ILinkService");
		
		if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tagService)
			throw new InvalidOperationException("ITagService must be of type ITagService");
		
		if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService categoryService)
			throw new InvalidOperationException("ICategoryService must be of type ICategoryService");

		CategoryService = categoryService;
		LinkService = linkService;
		TagService = tagService;
		Decoder = new HtmlDecoder();
		InitializeComponent();
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (e.Parameter is not Link link)
			return;
		
		editingLink = link;
		UrlBox.Text = editingLink.Url;
		TitleBox.Text = editingLink.Title;
		DescriptionBox.Text = editingLink.Description;

		if (string.IsNullOrEmpty(editingLink.ThumbnailName))
		{
			SetDefaultThumbnailImage();
		}
		else
		{
			var imagePath = Path.Combine(App.Current.ThumbnailDirectory, editingLink.ThumbnailName);
			SetSavedThumbnailImage(editingLink.ThumbnailName, imagePath);
		}
		
		// Set the tags inside the ListView
		var colorConverter = new ColorConverter();
		foreach (var tagID in editingLink.TagIDs)
		{
			var tag = await TagService.GetTagAsync(tagID);
			if (tag.ID == -1 || tag.CategoryID is null)
				continue;
			
			var category = await CategoryService.GetItemAsync((int) tag.CategoryID);
			if (colorConverter.Convert(category.Color, typeof(SolidColorBrush), null, null) is SolidColorBrush solidBrush) 
				tag.CategoryColor = solidBrush.Color;
			
			TagListViewItems.Add(tag);
		}
	}
	
	#region Thumbnail logic

	private async void UploadButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
			{
				// Disable the button to avoid double-clicking.
				UploadButton.IsEnabled = false;

				var picker = new FileOpenPicker
				{
					CommitButtonText = "Pick file",
					SuggestedStartLocation = PickerLocationId.PicturesLibrary,
					ViewMode = PickerViewMode.Thumbnail,
					FileTypeFilter = { ".jpeg", ".jpg", ".png" }
				};

				var windowHandle = WindowNative.GetWindowHandle(App.Current.Window);
				InitializeWithWindow.Initialize(picker, windowHandle);

				var file = await picker.PickSingleFileAsync();
				if (file is not null)
					SetNotSavedThumbnailImage(file.Path);

				Console.WriteLine(file != null ? "Picked: " + file.Path : "No file selected.");
			}
			else
			{
				Console.WriteLine("The user clicked UploadButton. This feature is allowed for: Windows 10.0.10240.0");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		finally
		{
			// Re-enable the button.
			UploadButton.IsEnabled = true;
		}
	}
	
	private async void OpenButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			// Disable the button to avoid double-clicking.
			OpenButton.IsEnabled = false;

			var picker = new FilePickerCustomView();
			var dialog = new ContentDialog
			{
				XamlRoot = XamlRoot,
				Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
				Title = "Pick thumbnail image",
				FullSizeDesired = true,
				MinWidth = 1280,
				MinHeight = 720,
				Content = picker
			};

			picker.ContentDialog = dialog;
			await dialog.ShowAsync();

			var selectedImage = picker.SelectedCustomImage;
			if (selectedImage is null) 
				return;
			
			SetSavedThumbnailImage(selectedImage.ImageName, selectedImage.ImagePath);
		}
		catch (IOException ioException)
		{
			Console.WriteLine(ioException.Message);
		}
		finally
		{
			// Re-enable the button.
			OpenButton.IsEnabled = true;
		}
	}

	private async void PasteButton_Click(object sender, RoutedEventArgs e)
	{
		var retrievedData = Clipboard.GetContent();
		if (retrievedData is null)
			return;

		try
		{
			var formats = retrievedData.AvailableFormats;
			foreach (var format in formats)
			{
				Console.WriteLine(format);
				if (format.Equals(StandardDataFormats.Text))
				{
					var text = (string) await retrievedData.GetDataAsync("AnsiText");
					TitleBox.Text = text;
				}

				// var contents = await retrievedData.GetDataAsync(format);
				// var ms = contents as MemoryStream;
				// var bContents = ms?.ToArray();
				// var sContents = contents as string;
				// Console.WriteLine($"bContents is not null: {bContents != null}\tsContents is not null: {sContents != null}");
			}

			// DataPackageView value = Clipboard.GetContent();
			// if (value.Contains(StandardDataFormats.Text))
			// {
			// 	TitleBox.Text = await value.GetTextAsync();
			// }
			// if (value.Contains(StandardDataFormats.Bitmap))
			// {
			// 	var reference = await value.GetBitmapAsync();
			// 	using var read = await reference.OpenReadAsync();
			// }
		}
		catch (COMException comException)
		{
			Console.WriteLine(comException.Message);
			TitleBox.Text = "Error with COMException: " + comException.HResult;
		}
	}
	
	private async void ExtractButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			ExtractButton.IsEnabled = false;

			var url = UrlBox.Text.Trim();
			if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out Uri? _))
				return;
			
			// TODO:
			
			// &#039; refers to an apostrophe.
			// &period; refers to '.'
			// &comma; refers to ','
			// $vert; refers to '|'
			// &sol; refers to '/'

			var metadata = MetadataScraper(url);
			if (metadata.TryGetValue("og:image", out string? imageURL))
				await ExtractThumbnail(imageURL);
			if (metadata.TryGetValue("og:title", out string? title))
				TitleBox.Text = title;
			if (metadata.TryGetValue("og:description", out string? description1))
				DescriptionBox.Text = description1;
			if (metadata.TryGetValue("description", out string? description2))
				DescriptionBox.Text = description2;
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		finally
		{
			ExtractButton.IsEnabled = true;
		}
	}
	
	[SuppressMessage("ReSharper", "ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract")]
	private Dictionary<string, string> MetadataScraper(string url)
	{
		var metadata = new Dictionary<string, string>();
		var webGet = new HtmlWeb();
		var document = webGet.Load(url);
		var webMetaTags = document.DocumentNode.SelectNodes("//meta");
		if (webMetaTags is null) 
			return metadata;

		// Some websites will have metadata defined with 'name' tag and others with 'property' tag.
		// In both cases, the value is inside 'content' tag.
		foreach (var tag in webMetaTags)
		{
			var tagProperty = tag.Attributes["property"];
			var tagContent = tag.Attributes["content"];
			var tagName = tag.Attributes["name"];

			AppendMetadataIfPresent(tagProperty, tagContent, ref metadata);
			AppendMetadataIfPresent(tagName, tagContent, ref metadata);
		}

		return metadata;
	}

	[SuppressMessage("ReSharper", "ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract")]
	private void AppendMetadataIfPresent(HtmlAttribute attribute, HtmlAttribute content, ref Dictionary<string, string> metadata)
	{
		if (attribute is null || string.IsNullOrEmpty(attribute.Value))
			return;
			
		foreach (var metadataAttribute in MetadataAttributes)
		{
			if (attribute.Value.ToLower().NotEquals(metadataAttribute))
				continue;

			metadata.Add(metadataAttribute, Decoder.Decode(content.Value));
			break;
		}
	}

	private async Task ExtractThumbnail(string imageURL)
	{
		var imageBytes = await App.Current.HttpClient.GetByteArrayAsync(imageURL);
		var imageExtension = Path.GetExtension(imageURL);
		
		// TODO:
		// Sometimes, an image metadata can contain something like ".jpg?143899"
		// When trying to get the image (without the numbers), a warning of violation of the ToS is given.

		if (imageExtension.Contains('?'))
		{
			Console.WriteLine("The image URL contains a question mark: " + imageExtension);
			return;
		}
		
		// if (imageExtension.Contains('?'))
			// imageExtension = imageURL.Split('?')[0];
		
		// TODO:
		// Apply a temporary name. If the link is not saved, or if user picks another thumbnail,
		// the former is to be deleted.
			
		// Download the image into the internal thumbnail directory.
		var imageName = Guid.NewGuid() + imageExtension;
		var imagePath = Path.Combine(App.Current.ThumbnailDirectory, imageName);
		await File.WriteAllBytesAsync(imagePath, imageBytes);
		Console.WriteLine("Image downloaded successfully using HttpClient.");
			
		SetSavedThumbnailImage(imageName, imagePath);
	}
	
	private void ClearButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			LinkThumbnailImage.Source = new BitmapImage(new Uri(Constants.DEFAULT_THUMBNAIL_IMAGE_PATH));
			thumbnailType = ThumbnailType.Default;
			thumbnailName = string.Empty;
		}
		catch (IOException ioException)
		{
			Console.WriteLine(ioException.Message);
		}
	}

	private void SetDefaultThumbnailImage()
	{
		LinkThumbnailImage.Source = new BitmapImage(new Uri(Constants.DEFAULT_THUMBNAIL_IMAGE_PATH));
		thumbnailType = ThumbnailType.Default;
		thumbnailName = string.Empty;
	}

	private void SetNotSavedThumbnailImage(string imagePath)
	{
		if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
		{
			Console.WriteLine($"The path '{imagePath}' does not lead to an image.");
			SetDefaultThumbnailImage();
			return;
		}
		
		LinkThumbnailImage.Source = new BitmapImage(new Uri(imagePath));
		thumbnailName = Guid.NewGuid() + Path.GetExtension(imagePath);
		thumbnailType = ThumbnailType.NotSaved;
		notSavedThumbnailPath = imagePath;
	}

	private void SetSavedThumbnailImage(string imageName, string imagePath)
	{
		if (!File.Exists(imagePath))
		{
			Console.WriteLine($"The path '{imagePath}' does not lead to an image.'");
			SetDefaultThumbnailImage();
			return;
		}
		
		LinkThumbnailImage.Source = new BitmapImage(new Uri(imagePath));
		thumbnailName = imageName;
		thumbnailType = ThumbnailType.Saved;
	}
	
	#endregion
	
	#region Main information logic
	
	private void UrlBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		HideUrlError();
	}
	
	private void ShowUrlError(string errorMessage)
	{
		UrlErrorBlock.Text = errorMessage;
		UrlErrorBlock.Visibility  = Visibility.Visible;
	}

	private void HideUrlError()
	{
		if (UrlErrorBlock.Visibility is Visibility.Visible)
			UrlErrorBlock.Visibility = Visibility.Collapsed;
	}
	
	private void TitleBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		HideTitleError();
	}

	private void ShowTitleError(string errorMessage)
	{
		TitleErrorBlock.Text = errorMessage;
		TitleErrorBlock.Visibility = Visibility.Visible;
	}

	private void HideTitleError()
	{
		if (TitleErrorBlock.Visibility is Visibility.Visible)
			TitleErrorBlock.Visibility = Visibility.Collapsed;
	}
	
	#endregion
	
	#region Tag information logic
	
	private async void TagSuggestBox_OnTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		try
		{
			HideTagSuggestionBoxQueryError();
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
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}
	
	private async void TagSuggestBox_OnQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		if (args.ChosenSuggestion is not null)
		{
			// User selected a suggestion from the AutoSuggestBox.
			if (args.ChosenSuggestion is not string chosenTag)
				return;

			if (chosenTag.Equals(NO_RESULTS_FOUND))
				return;
			
			await TryAddingTagQuery(chosenTag);
			TagSuggestBox.Text = string.Empty;
			sender.ItemsSource = new List<string>();
		}
		else
		{
			// User confirmed the text from the AutoSuggestBox.
			if (string.IsNullOrWhiteSpace(args.QueryText))
				return;
			
			var tagName = args.QueryText.ToLower();
			var tagNameIsValid = await TagService.TagWithNameExistsAsync(tagName);
			if (tagNameIsValid)
			{
				// The tag with this name exists in the database.
				await TryAddingTagQuery(tagName);
				TagSuggestBox.Text = string.Empty;
				sender.ItemsSource = new List<string>();
			}
			else
			{
				// The tag does not exist. Prompt the user to dynamically create it now.
				TagSuggestBox.Text = string.Empty;
				sender.ItemsSource = new List<string>();
				
				var window = new DynamicTagCreationModal
				{
					TagNameProposal = tagName,
					OnDynamicTagCreationSuccessCallback = OnDynamicTagCreationSuccess
				};
				window.Activate();
			}
		}
	}

	private async void OnDynamicTagCreationSuccess(Tag tagDetails)
	{
		try
		{
			await TryAddingTagQuery(tagDetails.Name);
			TagSuggestBox.Text = string.Empty;
			TagSuggestBox.ItemsSource = new List<string>();
		}
		catch (Exception ex)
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

		// Try removing the tag item from ListView's items, using tag.name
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

	private void ShowTagSuggestionBoxQueryError()
	{
		TagSuggestBox.BorderBrush = new SolidColorBrush(Colors.Red);
		TagSuggestBox.BorderThickness = new Thickness(1);
		SuggestionError.Visibility = Visibility.Visible;
	}

	private void HideTagSuggestionBoxQueryError()
	{
		if (SuggestionError.Visibility is Visibility.Collapsed) 
			return;
		
		SuggestionError.Visibility = Visibility.Collapsed;
		TagSuggestBox.BorderThickness = new Thickness(0);
		TagSuggestBox.BorderBrush = null;
	}
	
	#endregion

	private async void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Console.WriteLine("ConfirmButton_OnClick");
			ConfirmButton.IsEnabled = false;
			CancelButton.IsEnabled = false;

			var url = UrlBox.Text.Trim();
			var title = TitleBox.Text.Trim();
			var description = DescriptionBox.Text.Trim();
			var userInputValid = await ValidateUserInput(url, title);
			if (!userInputValid)
				return;

			var linkDetails = new Link
			{
				Url = url,
				Title = title,
				Description = description,
				TagIDs = TagListViewItems.Select(tag => tag.ID),
				ThumbnailName = thumbnailType switch
				{
					ThumbnailType.Default  => string.Empty,
					ThumbnailType.NotSaved => thumbnailName,
					ThumbnailType.Saved    => thumbnailName,
					_                      => string.Empty
				}
			};

			var success = editingLink is null
				? await LinkService.CreateLinkAsync(linkDetails)
				: await LinkService.UpdateLinkAsync(editingLink.ID, linkDetails);

			if (!success)
			{
				await DialogUtils.ShowSimpleMessageDialog(XamlRoot, "Error", 
					"An error occurred while trying to process the request to create a Link.");
			}
			
			if (thumbnailType is ThumbnailType.NotSaved)
				CopyImageToInternalDirectory();
				
			Frame.GoBack();
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
		finally
		{
			ConfirmButton.IsEnabled = true;
			CancelButton.IsEnabled = true;
		}
	}

	private async Task<bool> ValidateUserInput(string url, string title)
	{
		try
		{
			if (string.IsNullOrEmpty(url))
			{
				ShowUrlError(URL_EMPTY);
				return false;
			}

			if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? _))
			{
				ShowUrlError(URL_INVALID);
				return false;
			}
			
			// Confirm URL uniqueness only if it's a new Link object
			// OR editing one already and the input information is different.
			if (editingLink is null || url.NotEquals(editingLink.Url))
			{
				if (await LinkService.LinkExistsWithUrlAsync(url))
				{
					await DialogUtils.ShowSimpleMessageDialog(XamlRoot, "URL", "A link with this URL already exists.");
					return false;
				}
			}
			
			if (string.IsNullOrEmpty(title))
			{
				ShowTitleError(TITLE_EMPTY);
				return false;
			}
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}

		return true;
	}

	private void CopyImageToInternalDirectory()
	{
		try
		{
			var destFileName = Path.Combine(App.Current.ThumbnailDirectory, thumbnailName);
			Console.WriteLine($"Saving '{notSavedThumbnailPath}' into '{destFileName}'...");
			File.Copy(notSavedThumbnailPath, destFileName);
		}
		catch (IOException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void CancelButton_OnClick(object sender, RoutedEventArgs e)
	{
		Frame.GoBack();
	}
	
}
