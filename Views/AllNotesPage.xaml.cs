using Microsoft.UI.Xaml.Controls;
using LifeTracker.Models;
using Microsoft.UI.Xaml;

namespace LifeTracker.Views;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class AllNotesPage : Page
{
    private readonly AllNotes notesModel = new();

    public AllNotesPage()
    {
        InitializeComponent();
    }

    private void NewNoteButton_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(NotePage));
    }

	private void ItemsView_ItemInvoked(ItemsView sender, ItemsViewItemInvokedEventArgs args)
	{
        Frame.Navigate(typeof(NotePage), args.InvokedItem);
	}
}
