using System;
using System.ComponentModel;
using System.Linq;

namespace VirtualKeyboard
{
	// Token: 0x02000004 RID: 4
	public class Macro
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000482D File Offset: 0x00002A2D
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00004835 File Offset: 0x00002A35
		public int ID { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000483E File Offset: 0x00002A3E
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00004846 File Offset: 0x00002A46
		public string Name { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000033 RID: 51 RVA: 0x0000484F File Offset: 0x00002A4F
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00004857 File Offset: 0x00002A57
		public string City { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00004860 File Offset: 0x00002A60
		public BindingList<MacroEvent> Events
		{
			get
			{
				if (this.events != null)
				{
					return this.events;
				}
				return null;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004872 File Offset: 0x00002A72
		public Macro()
		{
			this.events = new BindingList<MacroEvent>();
			this.ID = 1;
			this.Name = "4";
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004897 File Offset: 0x00002A97
		public void RemoveLast()
		{
			if (this.events.Count - 1 >= 0)
			{
				this.events.RemoveAt(this.events.Count - 1);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000048C1 File Offset: 0x00002AC1
		public void RemoveAt(int idx)
		{
			if (this.events.ElementAtOrDefault(idx) != null)
			{
				this.events.RemoveAt(idx);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000048DD File Offset: 0x00002ADD
		public void AddEvent(MacroEvent newEvent)
		{
			this.events.Add(newEvent);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000048EB File Offset: 0x00002AEB
		public void Clear()
		{
			this.events.Clear();
		}

		// Token: 0x04000040 RID: 64
		private BindingList<MacroEvent> events;
	}
}
