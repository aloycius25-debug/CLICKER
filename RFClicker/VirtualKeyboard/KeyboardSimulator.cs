using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace VirtualKeyboard
{
	// Token: 0x02000003 RID: 3
	internal class KeyboardSimulator
	{
		// Token: 0x06000029 RID: 41
		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetWindowPos(IntPtr hwnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);

		// Token: 0x0600002A RID: 42
		[DllImport("user32.dll")]
		private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x0600002B RID: 43
		[DllImport("user32.dll")]
		public static extern int SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr lParam);

		// Token: 0x0600002C RID: 44 RVA: 0x00004784 File Offset: 0x00002984
		public void SetTargetWindow()
		{
			this._targetWindow = Form1._targetWindow;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004794 File Offset: 0x00002994
		public void SendSimulatedInput(int key)
		{
			KeyboardSimulator.SendMessage(this._targetWindow.MainWindowHandle, 6, (IntPtr)1, (IntPtr)0);
			KeyboardSimulator.SendMessage(this._targetWindow.MainWindowHandle, 256, (IntPtr)key, (IntPtr)0);
			KeyboardSimulator.SendMessage(this._targetWindow.MainWindowHandle, 257, (IntPtr)key, (IntPtr)0);
			KeyboardSimulator.SendMessage(this._targetWindow.MainWindowHandle, 134, (IntPtr)0, (IntPtr)0);
		}

		// Token: 0x04000037 RID: 55
		private Process _targetWindow;

		// Token: 0x04000038 RID: 56
		private const int WM_ACTIVATE = 6;

		// Token: 0x04000039 RID: 57
		private const int WM_KEYDOWN = 256;

		// Token: 0x0400003A RID: 58
		private const int WM_KEYUP = 257;

		// Token: 0x0400003B RID: 59
		private const int WM_CHAR = 258;

		// Token: 0x0400003C RID: 60
		private const int WM_NCACTIVATE = 134;
	}
}
