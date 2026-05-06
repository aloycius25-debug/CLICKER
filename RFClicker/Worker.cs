using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace RFClicker
{
	// Token: 0x02000012 RID: 18
	internal class Worker
	{
		// Token: 0x0600009E RID: 158 RVA: 0x000054F6 File Offset: 0x000036F6
		public Worker()
		{
			this.BackgroundWorker.WorkerSupportsCancellation = false;
			this.BackgroundWorker.WorkerReportsProgress = true;
		}

		// Token: 0x0600009F RID: 159
		[DllImport("user32.dll")]
		public static extern int FindWindow(string lpClassName, string lpWindowName);

		// Token: 0x060000A0 RID: 160
		[DllImport("user32.dll")]
		public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x060000A1 RID: 161 RVA: 0x00005524 File Offset: 0x00003724
		public void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
			while (this.targetWindow != null)
			{
				Worker.SendMessage(this.targetWindow.MainWindowHandle, 6U, (IntPtr)1, (IntPtr)0);
				Worker.SendMessage(this.targetWindow.MainWindowHandle, 256U, (IntPtr)112, (IntPtr)0);
				Thread.Sleep(100);
				Worker.SendMessage(this.targetWindow.MainWindowHandle, 258U, (IntPtr)((int)ushort.Parse("119")), (IntPtr)1);
				Worker.SendMessage(this.targetWindow.MainWindowHandle, 257U, (IntPtr)112, (IntPtr)0);
				Thread.Sleep(1000);
				Application.DoEvents();
			}
		}

		// Token: 0x04000060 RID: 96
		public BackgroundWorker BackgroundWorker = new BackgroundWorker();

		// Token: 0x04000061 RID: 97
		public bool _recording;

		// Token: 0x04000062 RID: 98
		private const uint WM_KEYDOWN = 256U;

		// Token: 0x04000063 RID: 99
		private const uint WM_KEYUP = 257U;

		// Token: 0x04000064 RID: 100
		private const uint WM_ACTIVATE = 6U;

		// Token: 0x04000065 RID: 101
		private const uint WM_CHAR = 258U;

		// Token: 0x04000066 RID: 102
		public Process targetWindow;
	}
}
