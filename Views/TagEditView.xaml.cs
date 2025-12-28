namespace LifeTracker.Views;

using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Models;
using Services;

public sealed partial class TagEditView : Page
{
	public ObservableCollection<Category> Categories { get; } = [];
	private readonly CategoryService categoryService = new();
	private readonly TagService tagService = new();
	private Tag? editingTag;
	
	public TagEditView()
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
		catch (Exception) { /* ignore */ }
	}

	protected override void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (e.Parameter is not Tag tag)
			return;

		editingTag = tag;
		NameBox.Text = tag.DisplayName;
		InternalName.Text = tag.InternalName;
		// TODO: Set the category in the CategoriesComboBox...
	}

	private void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
	{
		throw new NotImplementedException();
	}

	private void CancelButton_OnClick(object sender, RoutedEventArgs e)
	{
		throw new NotImplementedException();
	}

	private void CategoriesComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		throw new NotImplementedException();
	}
	
}
