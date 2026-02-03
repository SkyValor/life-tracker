namespace LifeTracker.Modals;

using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Models;
using System;
using System.Runtime.InteropServices;
using WinRT.Interop;

public sealed partial class DynamicTagCreationModal
{
	public string TagNameProposal { set => ModalView.TagNameProposal = value; }
	public Action<Tag>? OnDynamicTagCreationSuccessCallback { set => ModalView.OnDynamicTagCreationSuccessCallback = value; }
	
	public DynamicTagCreationModal()
	{
		InitializeComponent();

		var appWindow = GetAppWindowForCurrentWindow();
		appWindow.Resize(new Windows.Graphics.SizeInt32(720, 500));

		var presenter = OverlappedPresenter.CreateForDialog();
		presenter.IsModal = true;
		presenter.IsResizable = true;

		// Set this modal window's owner (the main application window).
		// The main window can be retrieved from App.xaml.cs if it's set as a static property.
		SetOwnership(appWindow, App.Current.Window!);
		
		appWindow.SetPresenter(presenter);
		appWindow.Show();

		ModalView.CloseCallback = CloseCallback;
	}

	private AppWindow GetAppWindowForCurrentWindow()
	{
		IntPtr hWnd = WindowNative.GetWindowHandle(this);
		WindowId myWndId = Win32Interop.GetWindowIdFromWindow(hWnd);
		return AppWindow.GetFromWindowId(myWndId);
	}

	// Sets the owner window of the modal window.
	private static void SetOwnership(AppWindow ownedAppWindow, Window ownerWindow)
	{
		// Get the HWND (window handle) of the owner window (main window).
		IntPtr parentHwnd = WindowNative.GetWindowHandle(ownerWindow);

		// Get the HWND of the AppWindow (modal window).
		IntPtr ownedHwnd = Win32Interop.GetWindowFromWindowId(ownedAppWindow.Id);

		// Set the owner window using SetWindowLongPtr for 64-bit systems
		// or SetWindowLong for 32-bit systems.
		if (IntPtr.Size == 8) // Check if the system is 64-bit
		{
			SetWindowLongPtr(ownedHwnd, -8, parentHwnd); // -8 = GWLP_HWNDPARENT
		}
		else // 32-bit system
		{
			SetWindowLong(ownedHwnd, -8, parentHwnd);
		}
	}

	// Import the Windows API function SetWindowLongPtr for modifying window properties on 64-bit systems.
	[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLongPtr")]
	public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	// Import the Windows API function SetWindowLong for modifying window properties on 32-bit systems.
	[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetWindowLong")]
	public static extern IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	private void CloseCallback()
	{
		Close();
		App.Current.Window?.Activate();
	}
	
}
