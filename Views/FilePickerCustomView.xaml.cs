namespace LifeTracker.Views;

using System;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Models;

public sealed partial class FilePickerCustomView
{
	public ContentDialog? ContentDialog { get; set; }
	public ObservableCollection<CustomImage> CustomImages { get; } = [];
	public CustomImage? SelectedCustomImage { get; private set; }
	
	public FilePickerCustomView()
	{
		InitializeComponent();

		Console.WriteLine("Initialize picker");
		var images = Directory.GetFiles(App.Current.ThumbnailDirectory);
		foreach (var imagePath in images)
		{
			CustomImages.Add(new CustomImage
			{
				ImageName = Path.GetFileName(imagePath),
				ImagePath = imagePath
			});
		}
	}
	
	private void GridItem_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
	{
		// When double-clicked, we assume one item was selected and perform the
		// primary button logic.
		ChooseButton_OnClick(sender, new RoutedEventArgs());
	}

	private void ChooseButton_OnClick(object sender, RoutedEventArgs e)
	{
		if (ImagesGridView.SelectedIndex == -1)
			return;
		
		SelectedCustomImage = CustomImages[ImagesGridView.SelectedIndex];
		Console.WriteLine(SelectedCustomImage.ImageName);
		ContentDialog?.Hide();
	}

	private void CancelButton_OnClick(object sender, RoutedEventArgs e)
	{
		ContentDialog?.Hide();
	}
	
}
