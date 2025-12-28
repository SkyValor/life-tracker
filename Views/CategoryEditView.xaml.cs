namespace LifeTracker.Views;

using System;
using System.Linq;
using System.Threading.Tasks;
using Windows.UI;
using Converters;
using Dialogs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Models;
using Pages;
using Services;

public sealed partial class CategoryEditView : Page
{
    private const string SUCCESS_TEXT = "Category saved successfully.";
    private const string RETURN_TO_PREVIOUS_VIEW_PROMPT = " Do you want to return to previous screen?";
    private const string INVALID_CATEGORY_NAME = "The name you are trying to assign already belong to another category.";

    private readonly CategoryService service = new();
    private Category? editingCategory;
    
    public CategoryEditView()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is not Category category) 
            return;
        
        Console.WriteLine($"OnNavigatedTo with Category colorString {category.Color}");
        editingCategory = category;
        NameBox.Text = editingCategory.Name;
        var converter = new ColorConverter();
        var convertedBrush = converter.Convert(category.Color, typeof(string), null, null);
        if (convertedBrush is SolidColorBrush brush)
            ColorPicker.Color = brush.Color;
    }

    private async void ConfirmButton_OnClick(object sender, RoutedEventArgs e)
    {
        try
        {
            Console.WriteLine("ConfirmButton_OnClick");
            ConfirmButton.IsEnabled = false;
            CancelButton.IsEnabled = false;
            
            Console.WriteLine("ValidationTask");
            var nameProposal = NameBox.Text.Trim();
            var allCategories = await service.GetItemsAsync();
            var validationFailed = allCategories.Any(category => category.Name == nameProposal);
            if (validationFailed)
            {
                Console.WriteLine("ValidationFailed");
                await ShowInvalidNameDialog();
            }
            else
            {
                Console.WriteLine("ValidationSucceeded");
                await CreateOrUpdate(nameProposal);
                var toReturn = await ShowReturnToPreviousScreenDialog();
                if (toReturn)
                {
                    // User chooses to return to previous screen.
                    Frame.Navigate(typeof(CategoriesPage));
                }
                else
                {
                    // User chooses to stay on this screen.
                    editingCategory = null;
                    NameBox.Text = string.Empty;
                    ColorPicker.Color = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
                }
            }
        
            Console.WriteLine("After validation task.");
            ConfirmButton.IsEnabled = true;
            CancelButton.IsEnabled = true;
        }
        catch (Exception) { /* ignore */ }
    }

    private async Task ShowInvalidNameDialog()
    {
        var content = new MessageDialogueContent();
        content.SetMessage(INVALID_CATEGORY_NAME);
        
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = "Invalid name",
            IsPrimaryButtonEnabled = false,
            CloseButtonText = "Understood",
            DefaultButton = ContentDialogButton.Close,
            Content = content
        };

        await dialog.ShowAsync();
    }
    
    private async Task<bool> ShowReturnToPreviousScreenDialog()
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = "Category saved"
        };

        var content = new MessageDialogueContent();
        if (Frame.CanGoBack)
        {
            content.SetMessage(SUCCESS_TEXT + RETURN_TO_PREVIOUS_VIEW_PROMPT);
            dialog.IsPrimaryButtonEnabled = true;
            dialog.PrimaryButtonText = "Return";
            dialog.CloseButtonText = "Stay here";
        }
        else
        {
            content.SetMessage(SUCCESS_TEXT);
            dialog.IsPrimaryButtonEnabled = false;
            dialog.CloseButtonText = "Understood";
        }
        
        dialog.Content = content;
        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }

    private async Task CreateOrUpdate(string name)
    {
        var color = ColorPicker.Color;
        var colorString = $"{color.R},{color.G},{color.B}";
        if (editingCategory is null)
        {
            Console.WriteLine("Creating new category");
            var category = new Category
            {
                ID = Guid.NewGuid(),
                Name = name,
                Color = colorString
            };
            
            await service.CreateItemAsync(category);
        }
        else
        {
            Console.WriteLine("Updating category");
            var newCategory = new Category
            {
                ID = editingCategory.ID,
                Name = name,
                Color = colorString
            };
            
            await service.UpdateFileAsync(editingCategory.ID.ToString(), newCategory);
        }
    }

    private void Cancel_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(CategoriesPage));
    }
}
