using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using LifeTracker.Models;
using System;
using Microsoft.UI.Xaml.Navigation;

namespace LifeTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class NotePage : Page
{
    private Note? noteModel;

    public NotePage()
    {
        InitializeComponent();
    }

	protected override void OnNavigatedFrom(NavigationEventArgs e)
    {
        base.OnNavigatedFrom(e);
        noteModel = e.Parameter is Note note ? note : new Note();
    }

	private async void SaveButton_Click(object sender, RoutedEventArgs e)
	{
        if (noteModel is null)
            return;

        await noteModel.SaveAsync();
	}

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (noteModel is null)
            return;
        
        await noteModel.DeleteAsync();

        if (Frame.CanGoBack)
            Frame.GoBack();
    }

}
