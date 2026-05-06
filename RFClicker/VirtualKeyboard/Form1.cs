using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RFClicker;

namespace VirtualKeyboard
{
	// Token: 0x02000002 RID: 2
	public partial class Form1 : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private void PaintCustomGroupBox(object sender, PaintEventArgs e)
		{
			GroupBox groupBox = (GroupBox)sender;
			Size size = TextRenderer.MeasureText(groupBox.Text, groupBox.Font);
			Rectangle clipRectangle = e.ClipRectangle;
			clipRectangle.Y += size.Height / 2;
			clipRectangle.Height -= size.Height / 2;
			ControlPaint.DrawBorder(e.Graphics, clipRectangle, this._borderColor, ButtonBorderStyle.Solid);
			Rectangle clipRectangle2 = e.ClipRectangle;
			clipRectangle2.X += 6;
			clipRectangle2.Width = size.Width;
			clipRectangle2.Height = size.Height;
			e.Graphics.FillRectangle(new SolidBrush(this.BackColor), clipRectangle2);
			e.Graphics.DrawString(groupBox.Text, groupBox.Font, new SolidBrush(this._textColor), clipRectangle2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002134 File Offset: 0x00000334
		public Form1()
		{
			this.InitializeComponent();
			this._recorder = new MacroRecorder(this);
			this.updateRecordedMacro();
			this.InitializeDataGridView();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000021F0 File Offset: 0x000003F0
		private int GetIndexOfRowWithId(DataGridView dataGrid, string id)
		{
			for (int i = 0; i < dataGrid.Rows.Count; i++)
			{
				if ((dataGrid.Rows[i].DataBoundItem as MacroEvent).getId() == id)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000223C File Offset: 0x0000043C
		private void MacroAdvance(MacroPlayer m, MacroEventArgs e)
		{
			this.currentMacroEvent = e.MacroEvent;
			int indexOfRowWithId = this.GetIndexOfRowWithId(this.grid, e.MacroEvent.getId());
			this.grid.Rows[indexOfRowWithId].Selected = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002284 File Offset: 0x00000484
		// (set) Token: 0x06000006 RID: 6 RVA: 0x0000228B File Offset: 0x0000048B
		public static Process _targetWindow { get; private set; }

		// Token: 0x06000007 RID: 7 RVA: 0x00002294 File Offset: 0x00000494
		public void updateStatusBar(string status, string message, Color color, string extra = "")
		{
			this.statusPanel.Controls.Clear();
			foreach (string text in new string[]
			{
				status,
				message,
				extra
			})
			{
				LabelAlign labelAlign = new LabelAlign();
				labelAlign.Font = new Font("Microsoft Sans Serif", labelAlign.Font.Size);
				labelAlign.Text = text;
				labelAlign.ForeColor = Color.FromArgb(255, 120, 120, 120);
				if (text == message)
				{
					labelAlign.ForeColor = color;
				}
				Size size = TextRenderer.MeasureText(labelAlign.Text, labelAlign.Font);
				labelAlign.Margin = new Padding(0, 0, 0, 0);
				labelAlign.Padding = new Padding(0, 0, 0, 0);
				labelAlign.Width = size.Width;
				this.statusPanel.Controls.Add(labelAlign);
			}
			base.Controls.Add(this.statusPanel);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000238C File Offset: 0x0000058C
		private void toggleControls(bool toggle)
		{
			this.comboBox1.Enabled = !toggle;
			this.viewAll.Enabled = !toggle;
			this.grid.UseWaitCursor = toggle;
			this.grid.MultiSelect = !toggle;
			this.SimpleDelayInput1.Enabled = !toggle;
			this.SimpleDelayInput2.Enabled = !toggle;
			this.SimpleDelayInput3.Enabled = !toggle;
			this.SimpleDelayInput4.Enabled = !toggle;
			this.recordBtn.Enabled = !toggle;
			this.clearMacroBtn.Enabled = !toggle;
			this.grid.DefaultCellStyle.SelectionBackColor = (toggle ? Color.Green : SystemColors.Highlight);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000244C File Offset: 0x0000064C
		private void startBtn_Click(object sender, EventArgs e)
		{
			if (this._recording)
			{
				this.updateStatusBar("Error:", "Stop Recording Before Playing", Color.DarkRed, "");
				return;
			}
			if (this._playingMacro)
			{
				return;
			}
			if (Form1._targetWindow == null)
			{
				this.updateStatusBar("Target:", "No Target Set", Color.DarkRed, "");
				return;
			}
			if (this._recorder.CurrentMacro.Events.Count > 0)
			{
				this.updateStatusBar("Macro:", "Running Recorded", Color.Green, string.Format("[{0}][{1}]", Form1._targetWindow.MainWindowTitle, Form1._targetWindow.Id));
				this._playingRecordedMacro = true;
				this._playingMacro = true;
				this._player.LoadMacro(this._recorder.CurrentMacro);
				this._player.PlayMacroAync();
				this.toggleControls(this._playingMacro);
			}
			if (this.recordedOnlyCheckBox)
			{
				return;
			}
			int num = 0;
			foreach (MacroSimple macroSimple in this.simpleMacros)
			{
				if (macroSimple.HasKey() && macroSimple.HasDelay())
				{
					this.updateStatusBar("Macro:", "Running Standard", Color.Green, string.Format("[{0}][{1}]", Form1._targetWindow.MainWindowTitle, Form1._targetWindow.Id));
					this.simplePlayers[num].LoadMacro(macroSimple);
					this.simplePlayers[num].PlayMacroSimple();
					this.simplePlayers[num].PlayMacroAync();
					this._playingMacro = true;
				}
				else if (!this._playingMacro)
				{
					this.updateStatusBar("Macro:", "No Macro Set", Color.DarkRed, "");
				}
				num++;
			}
			this.toggleControls(this._playingMacro);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002608 File Offset: 0x00000808
		private void stopBtn_Click(object sender, EventArgs e)
		{
			if (this._playingRecordedMacro)
			{
				this._player.CancelPlayback();
			}
			if (this._playingMacro)
			{
				this.updateStatusBar("Macro:", "Stopped", Color.DarkRed, "");
				foreach (MacroPlayer macroPlayer in this.simplePlayers)
				{
					if (macroPlayer.IsPlaying)
					{
						macroPlayer.CancelPlayback();
					}
				}
			}
			this._playingMacro = false;
			this.toggleControls(this._playingMacro);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002684 File Offset: 0x00000884
		private void updateComboBox()
		{
			this.comboBox1.Items.Clear();
			this._processes = ProcessList.GetFilteredProcesses(this._d3dWindowOnly ? "" : "D3D Window");
			if (this._processes.Count < 1)
			{
				this.updateStatusBar("Target: No RF Window Found", "", Color.DarkRed, "");
			}
			foreach (KeyValuePair<Process, string> keyValuePair in this._processes)
			{
				int id = keyValuePair.Key.Id;
				string name = keyValuePair.Key.MainWindowTitle + string.Format(" [{0}]", id);
				this.comboBox1.Items.Add(new ComboBoxItem(name, keyValuePair.Key));
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002770 File Offset: 0x00000970
		private void comboBox1_DropDown(object sender, EventArgs e)
		{
			this.updateComboBox();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002778 File Offset: 0x00000978
		private void viewAll_CheckedChanged(object sender, EventArgs e)
		{
			this._d3dWindowOnly = this.viewAll.Checked;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000278C File Offset: 0x0000098C
		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			Form1._targetWindow = (this.comboBox1.SelectedItem as ComboBoxItem).Value;
			this.updateStatusBar("Target:", "Set", Color.Green, string.Format("[{0}][{1}]", Form1._targetWindow.MainWindowTitle, Form1._targetWindow.Id));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000027EC File Offset: 0x000009EC
		private void KeystrokeInput1_KeyDown(object sender, KeyEventArgs e)
		{
			this.selectedKey1.key = e.KeyValue;
			this.keystrokeInput1.Text = this.selectedKey1.ToString();
			this.groupBox1.Focus();
			e.SuppressKeyPress = true;
			this.simpleMacros[0].SetKeyEvent(new MacroKeyEvent(new MacroKey(e.KeyValue)));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002850 File Offset: 0x00000A50
		private void KeystrokeInput2_KeyDown(object sender, KeyEventArgs e)
		{
			this.selectedKey2.key = e.KeyValue;
			this.keystrokeInput2.Text = this.selectedKey2.ToString();
			e.SuppressKeyPress = true;
			this.simpleMacros[1].SetKeyEvent(new MacroKeyEvent(new MacroKey(e.KeyValue)));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000028A8 File Offset: 0x00000AA8
		private void KeystrokeInput3_KeyDown(object sender, KeyEventArgs e)
		{
			this.selectedKey3.key = e.KeyValue;
			this.keystrokeInput3.Text = this.selectedKey3.ToString();
			e.SuppressKeyPress = true;
			this.simpleMacros[2].SetKeyEvent(new MacroKeyEvent(new MacroKey(e.KeyValue)));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002900 File Offset: 0x00000B00
		private void KeystrokeInput4_KeyDown(object sender, KeyEventArgs e)
		{
			this.selectedKey4.key = e.KeyValue;
			this.keystrokeInput4.Text = this.selectedKey4.ToString();
			e.SuppressKeyPress = true;
			this.simpleMacros[3].SetKeyEvent(new MacroKeyEvent(new MacroKey(e.KeyValue)));
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002958 File Offset: 0x00000B58
		private void Form1_Load(object sender, EventArgs e)
		{
			this.updateComboBox();
			byte[] bytes = Convert.FromBase64String("Y3lwdG8gW0NyaXRpY2FsXQ ==");
			this.label3.Text = (Encoding.UTF8.GetString(bytes) ?? "");
			if (this.comboBox1.Items.Count >= 1)
			{
				this.comboBox1.SelectedIndex = 0;
			}
			for (int i = 0; i < this.simpleMacros.Length; i++)
			{
				this.simpleMacros[i] = new MacroSimple();
				this.simplePlayers[i] = new MacroPlayer();
			}
			this._player = new MacroPlayer();
			this._player.MacroAdv += this.MacroAdvance;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002A04 File Offset: 0x00000C04
		private void clearInput_Click(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(((Button)sender).Tag);
			(new TextBox[]
			{
				this.keystrokeInput1,
				this.keystrokeInput2,
				this.keystrokeInput3,
				this.keystrokeInput4
			})[num].Clear();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002A54 File Offset: 0x00000C54
		private void SimpleDelayInput_ValueChanged(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(((NumericUpDown)sender).Tag);
			NumericUpDown[] array = new NumericUpDown[]
			{
				this.SimpleDelayInput1,
				this.SimpleDelayInput2,
				this.SimpleDelayInput3,
				this.SimpleDelayInput4
			};
			this.simpleMacros[num].SetDelayEvent(new MacroDelayEvent((long)array[num].Value));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002ABC File Offset: 0x00000CBC
		private void recordBtn_Click(object sender, MouseEventArgs e)
		{
			if (this.handled)
			{
				this.handled = false;
				return;
			}
			this.recordBtn.Text = (this._recording ? "Record" : "Stop");
			this._recording = !this._recording;
			if (this._recording)
			{
				this._recorder.StartRecording();
				return;
			}
			this._recorder.StopRecording();
			this.updateStatusBar("Macro:", "Stopped Recording", Color.DarkRed, "");
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002B40 File Offset: 0x00000D40
		public void updateRecordedMacro()
		{
			this.grid.AutoGenerateColumns = true;
			this.grid.DataSource = this._recorder.CurrentMacro.Events;
			this.MacroTypeColumn = new DataGridViewTextBoxColumn();
			this.MacroTypeColumn.Width = 160;
			this.MacroTypeColumn.Name = "MacroType";
			this.grid.Columns.Add(this.MacroTypeColumn);
			this.MacroDataColumn = new DataGridViewTextBoxColumn();
			this.MacroDataColumn.Width = 60;
			this.MacroDataColumn.ReadOnly = true;
			this.MacroDataColumn.Name = "MacroData";
			this.grid.Columns.Add(this.MacroDataColumn);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002C04 File Offset: 0x00000E04
		public void InitializeDataGridView()
		{
			this.grid.RowsDefaultCellStyle.BackColor = Color.DimGray;
			this.grid.AlternatingRowsDefaultCellStyle.BackColor = Color.Gray;
			this.grid.BackgroundColor = Color.FromArgb(255, 50, 50, 50);
			this.grid.BorderStyle = BorderStyle.None;
			this.grid.DefaultCellStyle.Padding = new Padding(3, 0, 3, 0);
			this.grid.AllowUserToAddRows = false;
			this.grid.AllowUserToDeleteRows = true;
			this.grid.AllowUserToOrderColumns = false;
			this.grid.ReadOnly = false;
			this.grid.EditMode = DataGridViewEditMode.EditOnF2;
			this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			this.grid.MultiSelect = true;
			this.grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
			this.grid.AllowUserToResizeColumns = false;
			this.grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.grid.AllowUserToResizeRows = false;
			this.grid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
			this.grid.RowHeadersVisible = false;
			this.grid.ColumnHeadersVisible = false;
			this.grid.ScrollBars = ScrollBars.Vertical;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002D2F File Offset: 0x00000F2F
		private void recordBtn_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Space || e.KeyValue == 13)
			{
				this.handled = true;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002D4C File Offset: 0x00000F4C
		private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002D4E File Offset: 0x00000F4E
		private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002D50 File Offset: 0x00000F50
		private void grid_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002D52 File Offset: 0x00000F52
		private void MacroEventListChanged(object sender, ListChangedEventArgs e)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002D54 File Offset: 0x00000F54
		private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			MacroEvent macroEvent = this.grid.Rows[e.RowIndex].DataBoundItem as MacroEvent;
			this.grid.Rows[e.RowIndex].Cells["MacroType"].Value = macroEvent.ToString();
			this.grid.Rows[e.RowIndex].Cells["MacroData"].Value = macroEvent.Type();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002DE4 File Offset: 0x00000FE4
		private void clearMacroBtn_Click(object sender, EventArgs e)
		{
			this._recording = false;
			this.recordBtn.Text = "Record";
			this._recorder.StopRecording();
			if (this._recorder.CurrentMacro.Events.Count > 1)
			{
				this.updateStatusBar("Macro:", "Cleared", Color.DarkRed, "");
			}
			else
			{
				this.updateStatusBar("Macro: Nothing To Clear", "", Color.DarkRed, "");
			}
			this.grid.Rows.Clear();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002E71 File Offset: 0x00001071
		private void recordedOnlyCheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			this.recordedOnlyCheckBox = this.recordedOnlyCheckBox1.Checked;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002E84 File Offset: 0x00001084
		private void grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			e.Control.KeyPress -= this.Column1_KeyPress;
			if (this.grid.CurrentCell.ColumnIndex == 0)
			{
				TextBox textBox = e.Control as TextBox;
				if (textBox != null)
				{
					this.inputBox = textBox;
					textBox.KeyPress += this.Column1_KeyPress;
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002EE4 File Offset: 0x000010E4
		private void Column1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (this.SelectedCell is MacroDelayEvent && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (this.SelectedCell is MacroKeyEvent)
			{
				this.NewInputFromEdit = new MacroKey(0);
				this.NewInputFromEdit.key = this.NewInputFromEdit.GetVchar(e.KeyChar);
				this.inputBox.Text = this.NewInputFromEdit.ToString();
				e.Handled = true;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002F74 File Offset: 0x00001174
		private void grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (this.SelectedCell is MacroDelayEvent)
			{
				MacroEvent macroEvent = (MacroDelayEvent)this.SelectedCell;
				int delay = Convert.ToInt32(this.grid[e.ColumnIndex, e.RowIndex].Value);
				macroEvent.SetDelay(delay);
			}
			if (this.SelectedCell is MacroKeyEvent)
			{
				((MacroKeyEvent)this.SelectedCell).SetKey(this.NewInputFromEdit.key);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002FE9 File Offset: 0x000011E9
		private void grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
		{
			this.SelectedCell = this.grid.Rows[e.RowIndex].DataBoundItem;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000300C File Offset: 0x0000120C
		private void grid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000300E File Offset: 0x0000120E
		private void grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x04000001 RID: 1
		private Color _borderColor = Color.FromArgb(255, 50, 50, 50);

		// Token: 0x04000002 RID: 2
		private Color _textColor = Color.FromArgb(255, 120, 120, 120);

		// Token: 0x04000003 RID: 3
		private MacroEvent currentMacroEvent;

		// Token: 0x04000004 RID: 4
		private MacroKey selectedKey1 = new MacroKey(0);

		// Token: 0x04000005 RID: 5
		private MacroKey selectedKey2 = new MacroKey(0);

		// Token: 0x04000006 RID: 6
		private MacroKey selectedKey3 = new MacroKey(0);

		// Token: 0x04000007 RID: 7
		private MacroKey selectedKey4 = new MacroKey(0);

		// Token: 0x04000008 RID: 8
		public bool recordedOnlyCheckBox;

		// Token: 0x0400000A RID: 10
		private bool _playingMacro;

		// Token: 0x0400000B RID: 11
		private bool _playingRecordedMacro;

		// Token: 0x0400000C RID: 12
		private bool _recording;

		// Token: 0x0400000D RID: 13
		private MacroSimple[] simpleMacros = new MacroSimple[4];

		// Token: 0x0400000E RID: 14
		private MacroPlayer[] simplePlayers = new MacroPlayer[4];

		// Token: 0x0400000F RID: 15
		private MacroPlayer[] recordPlayers = new MacroPlayer[1];

		// Token: 0x04000010 RID: 16
		private MacroPlayer _player;

		// Token: 0x04000011 RID: 17
		public MacroRecorder _recorder;

		// Token: 0x04000012 RID: 18
		private IDictionary<Process, string> _processes = new Dictionary<Process, string>();

		// Token: 0x04000013 RID: 19
		private bool _d3dWindowOnly;

		// Token: 0x04000014 RID: 20
		private DataGridViewTextBoxColumn MacroDataColumn;

		// Token: 0x04000015 RID: 21
		private DataGridViewTextBoxColumn MacroTypeColumn;

		// Token: 0x04000016 RID: 22
		private bool handled;

		// Token: 0x04000017 RID: 23
		private object SelectedCell;

		// Token: 0x04000018 RID: 24
		private TextBox inputBox;

		// Token: 0x04000019 RID: 25
		private MacroKey NewInputFromEdit;
	}
}
