namespace LifeTracker.Views;

using System.Collections.ObjectModel;
using Windows.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Models;

public sealed partial class CategoryDialog : ContentDialog
{
    public string CategoryName { get; private set; } = string.Empty;
    public Color CategoryColor { get; private set; }
    public ObservableCollection<Category> Categories { get; set; } = [];
    public bool CanClose { get; private set; }

    public CategoryDialog()
    {
        InitializeComponent();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        CanClose = false;
    }

    private void Name_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        CategoryName = Name.Text;
        if (CategoryName.Length == 0)
            CanClose = false;
    }

    private void ColorPicker_OnColorChanged(ColorPicker sender, ColorChangedEventArgs args)
    {
        CategoryColor = args.NewColor;
    }

    private async void OnPrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        // TODO: Check if a category with this name already exists.
    }

    private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        throw new System.NotImplementedException();
        
    }
}
