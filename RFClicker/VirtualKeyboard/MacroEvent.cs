using System;

namespace VirtualKeyboard
{
	// Token: 0x02000006 RID: 6
	public abstract class MacroEvent
	{
		// Token: 0x06000045 RID: 69 RVA: 0x0000499B File Offset: 0x00002B9B
		public virtual string getId()
		{
			return "";
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000049A2 File Offset: 0x00002BA2
		public virtual void SetDelay(int delay)
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000049A4 File Offset: 0x00002BA4
		public virtual void SetKey(int key)
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000049A6 File Offset: 0x00002BA6
		public virtual string Type()
		{
			return "";
		}
	}
}
