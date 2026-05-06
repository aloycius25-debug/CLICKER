using System;

namespace VirtualKeyboard
{
	// Token: 0x0200000A RID: 10
	internal class MacroKeyEvent : MacroEvent
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00004C2D File Offset: 0x00002E2D
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00004C35 File Offset: 0x00002E35
		public string secondary { get; set; }

		// Token: 0x0600005C RID: 92 RVA: 0x00004C40 File Offset: 0x00002E40
		public MacroKeyEvent(MacroKey key)
		{
			this._id = Guid.NewGuid().ToString();
			this._key = key;
			this.secondary = "Keypress";
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004C8A File Offset: 0x00002E8A
		public override string getId()
		{
			return this._id;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004C92 File Offset: 0x00002E92
		public bool HasKey()
		{
			return this._key.key > 0;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00004CA2 File Offset: 0x00002EA2
		public int GetKeycode()
		{
			return this._key.key;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004CAF File Offset: 0x00002EAF
		public override string Type()
		{
			return "Keypress";
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004CB6 File Offset: 0x00002EB6
		public override void SetKey(int newkey)
		{
			this._key.key = newkey;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004CC4 File Offset: 0x00002EC4
		public override string ToString()
		{
			return this._key.ToString();
		}

		// Token: 0x04000046 RID: 70
		private MacroKey _key = new MacroKey(0);

		// Token: 0x04000047 RID: 71
		private string _id;
	}
}
