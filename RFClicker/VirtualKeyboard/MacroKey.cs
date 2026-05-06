using System;

namespace VirtualKeyboard
{
	// Token: 0x02000008 RID: 8
	internal class MacroKey : MacroKeyBase
	{
		// Token: 0x0600004D RID: 77 RVA: 0x000049CE File Offset: 0x00002BCE
		public MacroKey(int key = 0)
		{
			this._key = key;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000049DD File Offset: 0x00002BDD
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000049E5 File Offset: 0x00002BE5
		public int key
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000049EE File Offset: 0x00002BEE
		public int GetVchar(char c)
		{
			return base.charToVirtualKey(c);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000049F7 File Offset: 0x00002BF7
		public override string ToString()
		{
			return base.KeyToString((uint)this._key).ToUpper();
		}

		// Token: 0x04000045 RID: 69
		private int _key;
	}
}
