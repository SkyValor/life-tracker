namespace LifeTracker.Views;

using System;
using Converters;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Models;
using Pages;
using Services;
using Utils;

public sealed partial class CategoryEditView
{
    private const string RETURN_PROMPT = """
                                         Category saved successfully!
                                         Do you want to return to previous screen?
                                         """;
    
    private readonly ICategoryService CategoryService;
    private Category? editingCategory;
    
    public CategoryEditView()
    {
        if (App.Current.Services.GetService(typeof(ICategoryService)) is not ICategoryService service)
            throw new InvalidOperationException("Service must be of type ICategoryService");
        
        CategoryService = service;
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is not Category category) 
            return;
        
        Console.WriteLine("OnNavigatedTo Category: " + category.Name);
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

            // We validate the uniqueness of the name input when creating a new category
            // or when editing one category and inserting a different name.
            if (editingCategory is null ||
                !editingCategory.Name.Equals(nameProposal, StringComparison.InvariantCultureIgnoreCase))
            {
                if (await CategoryService.FileExistsWithName(nameProposal))
                {
                    ShowNameValidationError(Constants.ErrorNameAlreadyExists);
                    return;
                }
            }
            
            var color = ColorPicker.Color;
            var colorString = $"{color.R},{color.G},{color.B}";
            if (editingCategory is null)
            {
                Console.WriteLine("Creating new category");
                await CategoryService.CreateItemAsync(new Category { Name = nameProposal, Color = colorString });
            }
            else
            {
                Console.WriteLine("Updating category");
                await CategoryService.UpdateFileAsync(editingCategory.ID, new Category { Name = nameProposal, Color = colorString });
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
            var screenReturn = await DialogUtils.ShowReturnPromptDialog(XamlRoot, "Category saved", RETURN_PROMPT);
            if (screenReturn)
            {
                Frame.GoBack();
            }
            else
            {
                NameBox.Text = string.Empty;
                ColorPicker.Color = Colors.White;
                editingCategory = null;
            }
        }
        catch (Exception ex) 
        {
            Console.WriteLine(ex.Message);
        }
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
    
    // private async Task<bool> ShowReturnToPreviousScreenDialog()
    // {
    //     var dialog = new ContentDialog
    //     {
    //         XamlRoot = XamlRoot,
    //         Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
    //         Title = "Category saved"
    //     };
    //
    //     var content = new MessageDialogueContent();
    //     if (Frame.CanGoBack)
    //     {
    //         content.SetMessage(SUCCESS_TEXT + RETURN_TO_PREVIOUS_VIEW_PROMPT);
    //         dialog.IsPrimaryButtonEnabled = true;
    //         dialog.PrimaryButtonText = "Return";
    //         dialog.CloseButtonText = "Stay here";
    //     }
    //     else
    //     {
    //         content.SetMessage(SUCCESS_TEXT);
    //         dialog.IsPrimaryButtonEnabled = false;
    //         dialog.CloseButtonText = "Understood";
    //     }
    //     
    //     dialog.Content = content;
    //     var result = await dialog.ShowAsync();
    //     return result == ContentDialogResult.Primary;
    // }

    private void Cancel_OnClick(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(CategoriesPage));
    }

    private void NameBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (NameErrorBlock.Visibility is Visibility.Collapsed)
            return;
        
        HideNameValidationError();
    }
    
}
