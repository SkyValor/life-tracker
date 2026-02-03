namespace LifeTracker.Utils;

using System;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Dialogs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

[SupportedOSPlatform("windows")]
public static class DialogUtils
{
    public static async Task<bool> ShowReturnPromptDialog(XamlRoot xamlRoot, string title, string contentMessage)
    {
        var content = new MessageDialogueContent();
        content.SetMessage(contentMessage);
        
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = title,
            IsPrimaryButtonEnabled = true,
            PrimaryButtonText = "Return",
            CloseButtonText = "Stay here",
            Content = content
        };

        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }

    public static async Task<bool> ShowDeleteConfirmationDialog(XamlRoot xamlRoot, string title, string contentMessage)
    {
        var content = new MessageDialogueContent();
        content.SetMessage(contentMessage);

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = title,
            IsPrimaryButtonEnabled = true,
            PrimaryButtonText = "Yes",
            CloseButtonText = "No",
            DefaultButton = ContentDialogButton.Primary,
            Content = content
        };
        
        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }

    public static async Task ShowSimpleMessageDialog(XamlRoot xamlRoot, string title, string contentMessage)
    {
        var content = new MessageDialogueContent();
        content.SetMessage(contentMessage);
        
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
            Title = title,
            PrimaryButtonText = "Ok",
            DefaultButton = ContentDialogButton.Primary,
            Content = content
        };
        #pragma warning restore CA1416
        
        await dialog.ShowAsync();
    }
    
}
