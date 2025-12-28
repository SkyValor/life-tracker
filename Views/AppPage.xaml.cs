namespace LifeTracker.Views;

using System;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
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

	private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
	{
		if (args.InvokedItemContainer is not null)
		{
			var pageName = args.InvokedItemContainer.Tag.ToString() ?? throw new Exception("Failed to load page without a name in Tag property.");
			var navPageType = Type.GetType(pageName);
			NavView_Navigate(navPageType, args.RecommendedNavigationTransitionInfo);
		}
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
		if (navPageType is not null && !Equals(preNavPageType, navPageType))
		{
			ContentFrame.Navigate(navPageType, null, transitionInfo);
			NavView.Header = "Links";
			//NavView.Content = navPageType;
		}
	}

	private void ContentFrame_OnNavigated(object sender, NavigationEventArgs e)
	{
		/*
		if (ContentFrame.SourcePageType is not null)
		{
			NavView.SelectedItem = NavView.MenuItems
				.OfType<NavigationViewItem>()
				.First(item => item.Tag.Equals(ContentFrame.SourcePageType.FullName.ToString()));

			NavView.Header = ((NavigationViewItem) NavView.SelectedItem)?.Content?.ToString();
		}
		*/
	}

	private void ContentFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
	{
		throw new Exception("Failed to load page " + e.SourcePageType.FullName);
	}

}
