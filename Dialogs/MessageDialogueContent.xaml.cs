namespace LifeTracker.Dialogs;

public sealed partial class MessageDialogueContent
{
    public MessageDialogueContent()
    {
        InitializeComponent();
    }

    public void SetMessage(string message) => MessageBox.Text = message;
    
}
