using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace LifeTracker
{
	/// <summary>
	/// An empty window that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			// Hide the default system title bar.
			ExtendsContentIntoTitleBar = true;
			// Replace system title bar with the WinUI TitleBar.
			SetTitleBar(AppTitleBar);
		}

		private void AppTitleBar_BackRequested(TitleBar sender, object args)
		{
			if (rootFrame.CanGoBack)
				rootFrame.GoBack();
		}

		private void AutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
		{
			var newText = sender.Text;
			Console.WriteLine($"TextChanged - {newText}");
		}

		private void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
		{

		}

		private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
		{

		}

	}
}
