namespace LifeTracker.Dialogs;

using Microsoft.UI.Xaml.Controls;

public sealed partial class MessageDialogueContent : Page
{
    public MessageDialogueContent()
    {
        InitializeComponent();
    }

    public void SetMessage(string message)=> MessageBox.Text = message;
    
}
