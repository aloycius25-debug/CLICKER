using System;

namespace VirtualKeyboard
{
	// Token: 0x02000005 RID: 5
	internal class MacroDelayEvent : MacroEvent
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000048F8 File Offset: 0x00002AF8
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00004900 File Offset: 0x00002B00
		public long _delay { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00004909 File Offset: 0x00002B09
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00004911 File Offset: 0x00002B11
		public string secondary { get; set; }

		// Token: 0x0600003F RID: 63 RVA: 0x0000491C File Offset: 0x00002B1C
		public MacroDelayEvent(long delay)
		{
			this._id = Guid.NewGuid().ToString();
			this._delay = delay;
			this.secondary = "Delay";
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000495A File Offset: 0x00002B5A
		public bool HasDelay()
		{
			return this._delay > 0L;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004966 File Offset: 0x00002B66
		public override string getId()
		{
			return this._id;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000496E File Offset: 0x00002B6E
		public override string Type()
		{
			return "Delay";
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004975 File Offset: 0x00002B75
		public override void SetDelay(int delay)
		{
			this._delay = (long)delay;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004980 File Offset: 0x00002B80
		public override string ToString()
		{
			return this._delay.ToString();
		}

		// Token: 0x04000042 RID: 66
		private string _id;
	}
}
