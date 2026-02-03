namespace LifeTracker
{
	using Microsoft.UI.Xaml;
	using Microsoft.UI.Xaml.Controls;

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
			if (RootFrame.CanGoBack)
				RootFrame.GoBack();
		}

	}
}
