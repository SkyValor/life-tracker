namespace LifeTracker.Views;

using System;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Pages;

public sealed partial class AppPage : Page
{
    public AppPage()
    {
        InitializeComponent();
    }

	private void NavView_Loaded(object sender, RoutedEventArgs e)
	{
		NavView.SelectedItem = NavView.MenuItems[0];
		NavView_Navigate(typeof(LinksPage), new EntranceNavigationTransitionInfo());
	}

	private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		if (args.IsSettingsSelected)
			ContentFrame.Navigate(typeof(SampleSettingsPage));
		else
		{
			var selectedItem = (NavigationViewItem) args.SelectedItem;
			if (selectedItem is null)
			{
				Debug.WriteLine("No item selected");
				return;
			}
			
			var selectedItemTag = (string) selectedItem.Tag;
			sender.Header = selectedItemTag;
			var pageName = "LifeTracker.Pages." + selectedItemTag;
			var pageType = Type.GetType(pageName);
			ContentFrame.Navigate(pageType);
		}
	}

	private void NavView_Navigate(Type navPageType, NavigationTransitionInfo transitionInfo)
	{
		var preNavPageType = ContentFrame.CurrentSourcePageType;
		if (preNavPageType == navPageType) 
			return;
		
		ContentFrame.Navigate(navPageType, null, transitionInfo);
		NavView.Header = "Links";
		//NavView.Content = navPageType;
	}

}
