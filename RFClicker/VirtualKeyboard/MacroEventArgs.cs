using System;

namespace VirtualKeyboard
{
	// Token: 0x02000007 RID: 7
	public class MacroEventArgs : EventArgs
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000049BE File Offset: 0x00002BBE
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000049B5 File Offset: 0x00002BB5
		public MacroEvent MacroEvent
		{
			get
			{
				return this.macroEvent;
			}
			set
			{
				this.macroEvent = value;
			}
		}

		// Token: 0x04000044 RID: 68
		private MacroEvent macroEvent;
	}
}
