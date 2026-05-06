using System;
using System.Diagnostics;

namespace RFClicker
{
	// Token: 0x0200000F RID: 15
	public class ComboBoxItem
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000534D File Offset: 0x0000354D
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00005355 File Offset: 0x00003555
		public string Name { get; private set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000535E File Offset: 0x0000355E
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00005366 File Offset: 0x00003566
		public Process Value { get; private set; }

		// Token: 0x06000091 RID: 145 RVA: 0x0000536F File Offset: 0x0000356F
		public ComboBoxItem(string name, Process process)
		{
			this.Name = name;
			this.Value = process;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005385 File Offset: 0x00003585
		public override string ToString()
		{
			return this.Name;
		}
	}
}
