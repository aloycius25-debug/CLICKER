using System;
using System.Windows.Forms;

namespace VirtualKeyboard
{
	// Token: 0x0200000E RID: 14
	internal static class Program
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00005336 File Offset: 0x00003536
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
