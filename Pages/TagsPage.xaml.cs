namespace LifeTracker.Pages;

using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Models;
using Services;
using Views;

public sealed partial class TagsPage : Page
{
	public ObservableCollection<Tag> Tags { get; } = [];
	private readonly TagService service = new();

	public TagsPage()
	{
		InitializeComponent();
		ReloadTags();
	}

	private async void ReloadTags()
	{
		try
		{
			Tags.Clear();
			foreach (var tag in await service.GetItemsAsync())
				Tags.Add(tag);
		}
		catch (Exception) { /* ignore */ }
	}

	private void CreateTagButton_Click(object sender, RoutedEventArgs e)
	{
		Frame.Navigate(typeof(TagEditView));
	}

	private void EditButton_Click(object sender, RoutedEventArgs e)
	{
		throw new NotImplementedException();
	}

	private void DeleteButton_OnClick(object sender, RoutedEventArgs e)
	{
		throw new NotImplementedException();
	}
}
