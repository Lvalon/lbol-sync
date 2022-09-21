using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

namespace LBoL.Core;

public static class CrossPlatformHelper
{
	[Flags]
	private enum WindowStyles : uint
	{
		WS_BORDER = 0x800000u,
		WS_CAPTION = 0xC00000u,
		WS_CHILD = 0x40000000u,
		WS_CLIPCHILDREN = 0x2000000u,
		WS_CLIPSIBLINGS = 0x4000000u,
		WS_DISABLED = 0x8000000u,
		WS_DLGFRAME = 0x400000u,
		WS_GROUP = 0x20000u,
		WS_HSCROLL = 0x100000u,
		WS_MAXIMIZE = 0x1000000u,
		WS_MAXIMIZEBOX = 0x10000u,
		WS_MINIMIZE = 0x20000000u,
		WS_MINIMIZEBOX = WS_GROUP,
		WS_OVERLAPPED = 0u,
		WS_OVERLAPPEDWINDOW = 0xCF0000u,
		WS_POPUP = 0x80000000u,
		WS_POPUPWINDOW = 0x80880000u,
		WS_SIZEFRAME = 0x40000u,
		WS_SYSMENU = 0x80000u,
		WS_TABSTOP = WS_MAXIMIZEBOX,
		WS_VISIBLE = 0x10000000u,
		WS_VSCROLL = 0x200000u
	}

	[Flags]
	private enum WindowStylesEx : uint
	{
		WS_EX_ACCEPTFILES = 0x10u,
		WS_EX_APPWINDOW = 0x40000u,
		WS_EX_CLIENTEDGE = 0x200u,
		WS_EX_COMPOSITED = 0x2000000u,
		WS_EX_CONTEXTHELP = 0x400u,
		WS_EX_CONTROLPARENT = 0x10000u,
		WS_EX_DLGMODALFRAME = 1u,
		WS_EX_LAYERED = 0x80000u,
		WS_EX_LAYOUTRTL = 0x400000u,
		WS_EX_LEFT = 0u,
		WS_EX_LEFTSCROLLBAR = 0x4000u,
		WS_EX_LTRREADING = 0u,
		WS_EX_MDICHILD = 0x40u,
		WS_EX_NOACTIVATE = 0x8000000u,
		WS_EX_NOINHERITLAYOUT = 0x100000u,
		WS_EX_NOPARENTNOTIFY = 4u,
		WS_EX_NOREDIRECTIONBITMAP = 0x200000u,
		WS_EX_OVERLAPPEDWINDOW = 0x300u,
		WS_EX_PALETTEWINDOW = 0x188u,
		WS_EX_RIGHT = 0x1000u,
		WS_EX_RIGHTSCROLLBAR = 0u,
		WS_EX_RTLREADING = 0x2000u,
		WS_EX_STATICEDGE = 0x20000u,
		WS_EX_TOOLWINDOW = 0x80u,
		WS_EX_TOPMOST = 8u,
		WS_EX_TRANSPARENT = 0x20u,
		WS_EX_WINDOWEDGE = 0x100u
	}

	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct WINDOWINFO
	{
		public uint cbSize;

		public RECT rcWindow;

		public RECT rcClient;

		public WindowStyles dwStyle;

		public WindowStylesEx dwExStyle;

		public uint dwWindowStatus;

		public uint cxWindowBorders;

		public uint cyWindowBorders;

		public ushort atomWindowType;

		public ushort wCreatorVersion;
	}

	private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

	private static readonly int ProcessId = Process.GetCurrentProcess().Id;

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowInfo(IntPtr hwnd, ref WINDOWINFO pwi);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	private static bool EnumProc(IntPtr hWnd, IntPtr lParam)
	{
		GetWindowThreadProcessId(hWnd, out var lpdwProcessId);
		if (lpdwProcessId == ProcessId)
		{
			WINDOWINFO pwi = default;
			pwi.cbSize = (uint)Marshal.SizeOf(pwi);
			GetWindowInfo(hWnd, ref pwi);
			if (pwi.dwStyle.HasFlag(WindowStyles.WS_VISIBLE))
			{
				((List<IntPtr>)GCHandle.FromIntPtr(lParam).Target).Add(hWnd);
			}
		}
		return true;
	}

	private static IntPtr GetMainWindow()
	{
		List<IntPtr> list = new List<IntPtr>();
		GCHandle value = GCHandle.Alloc(list, GCHandleType.Pinned);
		EnumWindows(EnumProc, GCHandle.ToIntPtr(value));
		value.Free();
		if (list.Count > 1)
		{
			UnityEngine.Debug.LogError("Multiple Window Exists");
		}
		return list.FirstOrDefault();
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetWindowTextW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetWindowText(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string lpString);

	public static void SetWindowTitle(string title)
	{
		IntPtr mainWindow = GetMainWindow();
		if (mainWindow != IntPtr.Zero)
		{
			if (!SetWindowText(mainWindow, title))
			{
				UnityEngine.Debug.LogError($"Failed to set window title: last error = {Marshal.GetLastWin32Error()}");
			}
		}
		else
		{
			UnityEngine.Debug.LogError($"Failed to get active window: last error = {Marshal.GetLastWin32Error()}");
		}
	}
}
