using System;
using System.Drawing;
using Silence.Hooking;
using Silence.Hooking.Windows;

namespace VirtualKeyboard
{
	// Token: 0x0200000C RID: 12
	public class MacroRecorder
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000050A4 File Offset: 0x000032A4
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000050AC File Offset: 0x000032AC
		public Macro CurrentMacro { get; private set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000050B5 File Offset: 0x000032B5
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000050BD File Offset: 0x000032BD
		public bool IsRunning { get; private set; }

		// Token: 0x0600007B RID: 123 RVA: 0x000050C6 File Offset: 0x000032C6
		public MacroRecorder(Form1 obj)
		{
			this.v = obj;
			this.hookManager = new HookManager();
			this.CurrentMacro = new Macro();
			this.hookManager.KeyDown += this.hookManager_KeyDown;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005102 File Offset: 0x00003302
		public void AddDelayEvent(long delay)
		{
			this.CurrentMacro.AddEvent(new MacroDelayEvent(delay));
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005115 File Offset: 0x00003315
		public void Clear()
		{
			this.CurrentMacro = new Macro();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005124 File Offset: 0x00003324
		internal void StartRecording()
		{
			this.v.updateStatusBar("Macro:", "Recording Macro", Color.Green, "");
			if (this.CurrentMacro == null)
			{
				this.Clear();
			}
			this.lastEventTime = DateTime.Now.Ticks;
			this.IsRunning = true;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005178 File Offset: 0x00003378
		internal void StopRecording()
		{
			this.CurrentMacro.AddEvent(new MacroDelayEvent(1000L));
			this.IsRunning = false;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005198 File Offset: 0x00003398
		private void hookManager_KeyDown(object sender, GlobalKeyEventHandlerArgs e)
		{
			if (this.IsRunning)
			{
				this.AddDelayEvent();
				MacroKey key = new MacroKey(e.VirtualKeyCode);
				this.CurrentMacro.AddEvent(new MacroKeyEvent(key));
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000051D0 File Offset: 0x000033D0
		private void AddDelayEvent()
		{
			long ticks = DateTime.Now.Ticks;
			long delay = (long)new TimeSpan(ticks - this.lastEventTime).TotalMilliseconds;
			this.CurrentMacro.AddEvent(new MacroDelayEvent(delay));
			this.lastEventTime = ticks;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000521A File Offset: 0x0000341A
		public Macro GetDataView()
		{
			return this.CurrentMacro;
		}

		// Token: 0x04000054 RID: 84
		private Form1 v;

		// Token: 0x04000056 RID: 86
		private long lastEventTime;

		// Token: 0x04000058 RID: 88
		private HookManager hookManager;
	}
}
