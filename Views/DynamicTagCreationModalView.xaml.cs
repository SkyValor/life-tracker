namespace LifeTracker.Views;

using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Models;
using Services;
using Utils;

public sealed partial class DynamicTagCreationModalView
{
	public int MaxTagNameLength => Constants.MaxTagNameLength;
	public int MaxDescriptionLength => Constants.MaxDescriptionLength;
	
	public ObservableCollection<Category> Categories { get; } = [];
	
	public string TagNameProposal
	{
		set => TagNameBox.Text = value;
	}
	public Action<Tag>? OnDynamicTagCreationSuccessCallback { get; set; }
	public Action? CloseCallback { get; set; }
	
	private readonly ITagService tagService;
	
	public DynamicTagCreationModalView()
	{
		if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService cService)
			throw new InvalidOperationException($"ICategoryService must be of type {typeof(ICategoryService)}");
		
		if (App.Current.Services.GetService(typeof(ITagService)) is not ITagService tService)
			throw new InvalidOperationException($"ITagService must be of type {typeof(ITagService)}");
		
		tagService = tService;
		foreach (var category in cService.GetItemsAsync().Result)
		{
			Categories.Add(category);
		}
		
		InitializeComponent();
	}

	private void TagNameBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		if (TagNameError.Opacity > 0.0)
			HideNameValidationError();
	}

	private async void CreateButton_OnClick(object sender, RoutedEventArgs e)
	{
		try
		{
			CreateButton.IsEnabled = false;
			CancelButton.IsEnabled = false;

			var nameProposal = TagNameBox.Text.Trim();
			if (!await ValidateNameAsync(nameProposal))
				return;

			var description = DescriptionBox.Text.Trim();
			var categoryIndex = CategoryComboBox.SelectedIndex;
			var tagDetails = new Tag
			{
				Name = nameProposal,
				Description = description,
				CategoryID = categoryIndex != -1 ? Categories[categoryIndex].ID : null
			};

			await tagService.CreateTagAsync(tagDetails);
			OnDynamicTagCreationSuccessCallback?.Invoke(tagDetails);
			CloseCallback?.Invoke();
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
		}
		finally
		{
			CreateButton.IsEnabled = true;
			CancelButton.IsEnabled = true;
		}
	}

	private void CancelButton_OnClick(object sender, RoutedEventArgs e)
	{
		CloseCallback?.Invoke();
	}
	
	private async Task<bool> ValidateNameAsync(string tagName)
	{
		try
		{
			if (string.IsNullOrEmpty(tagName))
			{
				ShowNameValidationError(Constants.ErrorNameEmpty);
				return false;
			}

			if (tagName.Length > MaxTagNameLength)
			{
				ShowNameValidationError(Constants.ErrorNameTooLong);
				return false;
			}

			if (await tagService.TagWithNameExistsAsync(tagName))
			{
				ShowNameValidationError(Constants.ErrorNameAlreadyExists);
				return false;
			}

			return true;
		}
		catch (SqliteException ex)
		{
			Console.WriteLine(ex.Message);
			return false;
		}
	}
	
	private void ShowNameValidationError(string errorMessage)
	{
		TagNameBox.BorderThickness = new Thickness(1);
		TagNameBox.BorderBrush = new SolidColorBrush(Colors.Red);
		TagNameError.Text = errorMessage;
		TagNameError.Opacity = 100.0;
	}
	
	private void HideNameValidationError()
	{
		TagNameBox.BorderThickness = new Thickness(0);
		TagNameError.Opacity = 0.0;
	}
	
}
