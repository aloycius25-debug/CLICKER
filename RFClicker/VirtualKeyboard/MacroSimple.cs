using System;
using System.ComponentModel;

namespace VirtualKeyboard
{
	// Token: 0x0200000D RID: 13
	public class MacroSimple
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00005222 File Offset: 0x00003422
		public BindingList<MacroEvent> Events
		{
			get
			{
				this.events[0] = this._key;
				this.events[1] = this._delay;
				if (this._key != null)
				{
					return this.events;
				}
				return null;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005258 File Offset: 0x00003458
		public bool HasKey()
		{
			return ((MacroKeyEvent)this._key).HasKey();
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000526A File Offset: 0x0000346A
		public bool HasDelay()
		{
			return ((MacroDelayEvent)this._delay).HasDelay();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000527C File Offset: 0x0000347C
		public string GetKey()
		{
			return ((MacroKeyEvent)this._key).ToString();
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000528E File Offset: 0x0000348E
		public string GetDelay()
		{
			return ((MacroDelayEvent)this._delay).ToString();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000052A0 File Offset: 0x000034A0
		public MacroSimple()
		{
			this.events.Add(new MacroKeyEvent(new MacroKey(0)));
			this.events.Add(new MacroDelayEvent(0L));
			this._key = new MacroKeyEvent(new MacroKey(0));
			this._delay = new MacroDelayEvent(0L);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005304 File Offset: 0x00003504
		public void SetKeyEvent(MacroEvent key)
		{
			this._key = key;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000530D File Offset: 0x0000350D
		public void SetDelayEvent(MacroEvent delay)
		{
			this._delay = delay;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005316 File Offset: 0x00003516
		public void Reset()
		{
			this._key = new MacroKeyEvent(new MacroKey(0));
			this._delay = new MacroDelayEvent(0L);
		}

		// Token: 0x04000059 RID: 89
		private MacroEvent _key;

		// Token: 0x0400005A RID: 90
		private MacroEvent _delay;

		// Token: 0x0400005B RID: 91
		private BindingList<MacroEvent> events = new BindingList<MacroEvent>();
	}
}
