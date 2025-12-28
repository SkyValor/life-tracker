namespace LifeTracker.Views
{
	using Microsoft.UI.Xaml.Controls;

	public sealed partial class TagDialog : ContentDialog
	{
		public TagDialog()
		{
			InitializeComponent();
		}

		private void DisplayName_TextChanged(object sender, TextChangedEventArgs e)
		{
			string internalName = DisplayName.Text.Replace(' ', '_');
			InternalName.Text = internalName;
		}

	}
}
