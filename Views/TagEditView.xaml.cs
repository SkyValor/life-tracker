namespace LifeTracker.Views;

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Models;
using Pages;
using Services;
using Utils;
using Colors = Microsoft.UI.Colors;

public sealed partial class TagEditView
{
	private const string RETURN_PROMPT = """
	                                     Tag saved successfully!
	                                     Do you want to return to previous screen?
	                                     """;
	
	public ObservableCollection<Category> Categories { get; } = [];
	
	private readonly ICategoryService CategoryService;
	private readonly ITagService TagService;
	private Tag? editingTag;
	
	public TagEditView()
	{
		if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService categoryService)
			throw new InvalidOperationException("CategoryService must be of type ICategoryService");
		
		if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tagService)
			throw new InvalidOperationException("TagService must be of type ITagService");
		
		CategoryService = categoryService;
		TagService = tagService;
		InitializeComponent();
		ReloadCategories();
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (e.Parameter is not Tag tag)
			return;
		
		editingTag = tag;
		NameBox.Text = tag.Name;
		DescriptionBox.Text = tag.Description;

		if (editingTag.CategoryID is null)
			return;
			
		if (Categories.Count == 0)
			ReloadCategories();

		if (Categories.Count == 0)
			return;
			
		var category = Categories.FirstOrDefault(cat => cat.ID == editingTag.CategoryID);
		if (category is null)
			return;
		
		var match = Categories.FirstOrDefault(cat => cat.ID == editingTag.CategoryID);
		if (match is null)
			return;
		
		CategoriesComboBox.SelectedIndex = Categories.IndexOf(match);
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

	private async void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Console.WriteLine("ConfirmButton_OnClick");
			ConfirmButton.IsEnabled = false;
			CancelButton.IsEnabled = false;
			
			var nameProposal = NameBox.Text.Trim();
			if (string.IsNullOrEmpty(nameProposal))
			{
				ShowNameValidationError(Constants.ErrorNameEmpty);
				return;
			}
			if (nameProposal.Length > 36)
			{
				ShowNameValidationError(Constants.ErrorNameTooLong);
				return;
			}
			if (await TagService.TagWithNameExistsAsync(nameProposal))
			{
				ShowNameValidationError(Constants.ErrorNameAlreadyExists);
				return;
			}

			var selectedIndex = CategoriesComboBox.SelectedIndex;
			if (editingTag is null)
			{
				Console.WriteLine("Creating a new tag...");
				await TagService.CreateTagAsync(new Tag
				{
					Name = nameProposal,
					Description = DescriptionBox.Text.Trim(),
					CategoryID = selectedIndex != -1 ? Categories[selectedIndex].ID : null
				});
				Console.WriteLine("Tag created!");
			}
			else
			{
				Console.WriteLine("Updating a tag...");
				await TagService.UpdateTagAsync(editingTag.ID, new Tag
				{
					Name = nameProposal,
					Description = DescriptionBox.Text.Trim(),
					CategoryID = selectedIndex != -1 ? Categories[selectedIndex].ID : null
				});
			}
			
			// If the query was executed without issues, we take it as a success.
			OnConfirmSuccess();
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		finally
		{
			ConfirmButton.IsEnabled = true;
			CancelButton.IsEnabled = true;
		}
	}

	private async void OnConfirmSuccess()
	{
		try
		{
			var screenReturn = await DialogUtils.ShowReturnPromptDialog(XamlRoot, "Tag saved", RETURN_PROMPT);
			if (screenReturn)
			{
				Frame.GoBack();
			}
			else
			{
				ClearForm();
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	private void ClearForm()
	{
		NameBox.Text = string.Empty;
		DescriptionBox.Text =  string.Empty;
		CategoriesComboBox.SelectedItem = null;
	}

	private void ShowNameValidationError(string errorMessage)
	{
		NameBox.BorderThickness = new Thickness(1);
		NameBox.BorderBrush = new SolidColorBrush(Colors.Red);
		NameErrorBlock.Text = errorMessage;
		NameErrorBlock.Visibility = Visibility.Visible;
	}

	private void HideNameValidationError()
	{
		NameBox.BorderThickness = new Thickness(0);
		NameErrorBlock.Visibility = Visibility.Collapsed;
	}

	private void CancelButton_OnClick(object sender, RoutedEventArgs e)
	{
		Frame.Navigate(typeof(TagsPage));
	}

	private void NameBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		if (NameErrorBlock.Visibility is Visibility.Collapsed)
			return;
		
		HideNameValidationError();
	}
	
}
