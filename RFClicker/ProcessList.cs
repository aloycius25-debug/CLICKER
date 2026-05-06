using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace RFClicker
{
	// Token: 0x02000011 RID: 17
	internal class ProcessList
	{
		// Token: 0x06000098 RID: 152
		[DllImport("user32.dll")]
		private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

		// Token: 0x06000099 RID: 153 RVA: 0x00005428 File Offset: 0x00003628
		private static void GetCurrentProcesses(string classFilter = "")
		{
			ProcessList._processes.Clear();
			foreach (Process process in Process.GetProcesses())
			{
				if (!string.IsNullOrEmpty(process.MainWindowTitle))
				{
					IntPtr mainWindowHandle = process.MainWindowHandle;
					StringBuilder stringBuilder = new StringBuilder(100);
					ProcessList.GetClassName(mainWindowHandle, stringBuilder, stringBuilder.Capacity);
					string text = stringBuilder.ToString();
					if (classFilter != "")
					{
						if (text == classFilter)
						{
							ProcessList._processes.Add(new KeyValuePair<Process, string>(process, text));
						}
					}
					else
					{
						ProcessList._processes.Add(new KeyValuePair<Process, string>(process, text));
					}
				}
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000054C4 File Offset: 0x000036C4
		public static IDictionary<Process, string> GetFilteredProcesses(string classFilter = "")
		{
			ProcessList.GetCurrentProcesses(classFilter);
			return ProcessList._processes;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000054D1 File Offset: 0x000036D1
		public static IDictionary<Process, string> GetProcesses()
		{
			ProcessList.GetCurrentProcesses("");
			return ProcessList._processes;
		}

		// Token: 0x0400005F RID: 95
		private static IDictionary<Process, string> _processes = new Dictionary<Process, string>();
	}
}
