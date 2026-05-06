using System;
using System.Threading;

namespace VirtualKeyboard
{
	// Token: 0x0200000B RID: 11
	internal class MacroPlayer
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000063 RID: 99 RVA: 0x00004CD4 File Offset: 0x00002ED4
		// (remove) Token: 0x06000064 RID: 100 RVA: 0x00004D0C File Offset: 0x00002F0C
		public event MacroPlayer.MacroAdvEvent MacroAdv;

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00004D41 File Offset: 0x00002F41
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00004D49 File Offset: 0x00002F49
		public bool IsPlaying { get; private set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00004D52 File Offset: 0x00002F52
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00004D5A File Offset: 0x00002F5A
		public Macro CurrentMacro { get; private set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00004D63 File Offset: 0x00002F63
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00004D6B File Offset: 0x00002F6B
		public MacroSimple CurrentSimpleMacro { get; private set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00004D74 File Offset: 0x00002F74
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00004D7C File Offset: 0x00002F7C
		private bool PlaySimple { get; set; }

		// Token: 0x0600006D RID: 109 RVA: 0x00004D85 File Offset: 0x00002F85
		public void PlayMacroSimple()
		{
			this.PlaySimple = true;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004D8E File Offset: 0x00002F8E
		public MacroPlayer()
		{
			this.keyboardSimulator = new KeyboardSimulator();
			this.RandomDelay = new Random();
			this.cancelled = false;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004DB4 File Offset: 0x00002FB4
		public void CancelPlayback()
		{
			object obj = MacroPlayer.monitor;
			lock (obj)
			{
				Monitor.Pulse(MacroPlayer.monitor);
				this.cancelled = this.IsPlaying;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004E04 File Offset: 0x00003004
		private void PlaySimpleMacro()
		{
			this.IsPlaying = true;
			object obj = MacroPlayer.monitor;
			lock (obj)
			{
				for (;;)
				{
					foreach (MacroEvent macroEvent in this.CurrentSimpleMacro.Events)
					{
						if (this.cancelled)
						{
							this.cancelled = false;
							return;
						}
						if (macroEvent is MacroDelayEvent)
						{
							MacroDelayEvent macroDelayEvent = (MacroDelayEvent)macroEvent;
							Monitor.Wait(MacroPlayer.monitor, (int)macroDelayEvent._delay);
							if (this.cancelled)
							{
								this.cancelled = false;
								return;
							}
						}
						else if (macroEvent is MacroKeyEvent)
						{
							MacroKeyEvent macroKeyEvent = (MacroKeyEvent)macroEvent;
							this.keyboardSimulator.SetTargetWindow();
							this.keyboardSimulator.SendSimulatedInput(macroKeyEvent.GetKeycode());
						}
					}
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004EF8 File Offset: 0x000030F8
		private void PlayMacro()
		{
			this.IsPlaying = true;
			object obj = MacroPlayer.monitor;
			lock (obj)
			{
				for (;;)
				{
					foreach (MacroEvent macroEvent in (this.PlaySimple ? this.CurrentSimpleMacro.Events : this.CurrentMacro.Events))
					{
						if (this.cancelled)
						{
							this.cancelled = false;
							return;
						}
						MacroEventArgs macroEventArgs = new MacroEventArgs();
						macroEventArgs.MacroEvent = macroEvent;
						this.MacroAdv(this, macroEventArgs);
						if (macroEvent is MacroDelayEvent)
						{
							MacroDelayEvent macroDelayEvent = (MacroDelayEvent)macroEvent;
							Monitor.Wait(MacroPlayer.monitor, (int)macroDelayEvent._delay);
							if (this.cancelled)
							{
								this.cancelled = false;
								return;
							}
						}
						else if (macroEvent is MacroKeyEvent)
						{
							MacroKeyEvent macroKeyEvent = (MacroKeyEvent)macroEvent;
							this.keyboardSimulator.SetTargetWindow();
							this.keyboardSimulator.SendSimulatedInput(macroKeyEvent.GetKeycode());
						}
					}
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005020 File Offset: 0x00003220
		public void LoadMacro(Macro macro)
		{
			this.CurrentMacro = macro;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00005029 File Offset: 0x00003229
		public void LoadMacro(MacroSimple macro)
		{
			this.CurrentSimpleMacro = macro;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005032 File Offset: 0x00003232
		public void StopMacro()
		{
			this.IsPlaying = false;
			this.macroThread.Abort();
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005048 File Offset: 0x00003248
		public void PlayMacroAync()
		{
			if (this.PlaySimple)
			{
				this.macroThread = new Thread(new ThreadStart(this.PlaySimpleMacro));
			}
			else
			{
				this.macroThread = new Thread(new ThreadStart(this.PlayMacro));
			}
			this.macroThread.Start();
		}

		// Token: 0x0400004A RID: 74
		public EventArgs e;

		// Token: 0x0400004B RID: 75
		private static object monitor = new object();

		// Token: 0x0400004C RID: 76
		private Thread macroThread;

		// Token: 0x0400004E RID: 78
		private KeyboardSimulator keyboardSimulator;

		// Token: 0x0400004F RID: 79
		private Random RandomDelay;

		// Token: 0x04000050 RID: 80
		private bool cancelled;

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000AB RID: 171
		public delegate void MacroAdvEvent(MacroPlayer m, MacroEventArgs e);
	}
}
