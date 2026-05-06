namespace VirtualKeyboard
{
	// Token: 0x02000002 RID: 2
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00003010 File Offset: 0x00001210
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003030 File Offset: 0x00001230
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VirtualKeyboard.Form1));
			this.startBtn = new global::System.Windows.Forms.Button();
			this.keystrokeInput1 = new global::System.Windows.Forms.TextBox();
			this.stopBtn = new global::System.Windows.Forms.Button();
			this.backgroundWorker1 = new global::System.ComponentModel.BackgroundWorker();
			this.comboBox1 = new global::System.Windows.Forms.ComboBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.viewAll = new global::System.Windows.Forms.CheckBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.groupBox2 = new global::System.Windows.Forms.GroupBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.SimpleDelayInput4 = new global::System.Windows.Forms.NumericUpDown();
			this.SimpleDelayInput3 = new global::System.Windows.Forms.NumericUpDown();
			this.SimpleDelayInput2 = new global::System.Windows.Forms.NumericUpDown();
			this.clearInput4 = new global::System.Windows.Forms.Button();
			this.SimpleDelayInput1 = new global::System.Windows.Forms.NumericUpDown();
			this.keystrokeInput4 = new global::System.Windows.Forms.TextBox();
			this.clearInput3 = new global::System.Windows.Forms.Button();
			this.keystrokeInput3 = new global::System.Windows.Forms.TextBox();
			this.clearInput2 = new global::System.Windows.Forms.Button();
			this.keystrokeInput2 = new global::System.Windows.Forms.TextBox();
			this.clearInput1 = new global::System.Windows.Forms.Button();
			this.recordBtn = new global::System.Windows.Forms.Button();
			this.clearMacroBtn = new global::System.Windows.Forms.Button();
			this.statusPanel = new global::System.Windows.Forms.FlowLayoutPanel();
			this.grid = new global::System.Windows.Forms.DataGridView();
			this.recordedOnlyCheckBox1 = new global::System.Windows.Forms.CheckBox();
			this.macroBindingSource = new global::System.Windows.Forms.BindingSource(this.components);
			this.label3 = new global::System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput4).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput3).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput2).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput1).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.macroBindingSource).BeginInit();
			base.SuspendLayout();
			this.startBtn.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.startBtn.FlatAppearance.BorderSize = 0;
			this.startBtn.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.startBtn.Location = new global::System.Drawing.Point(355, 182);
			this.startBtn.Name = "startBtn";
			this.startBtn.Size = new global::System.Drawing.Size(104, 24);
			this.startBtn.TabIndex = 0;
			this.startBtn.TabStop = false;
			this.startBtn.Text = "start";
			this.startBtn.UseVisualStyleBackColor = false;
			this.startBtn.Click += new global::System.EventHandler(this.startBtn_Click);
			this.keystrokeInput1.BackColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.keystrokeInput1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.keystrokeInput1.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.keystrokeInput1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.keystrokeInput1.ForeColor = global::System.Drawing.Color.White;
			this.keystrokeInput1.Location = new global::System.Drawing.Point(9, 21);
			this.keystrokeInput1.Name = "keystrokeInput1";
			this.keystrokeInput1.Size = new global::System.Drawing.Size(43, 20);
			this.keystrokeInput1.TabIndex = 1;
			this.keystrokeInput1.TabStop = false;
			this.keystrokeInput1.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.keystrokeInput1.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.KeystrokeInput1_KeyDown);
			this.stopBtn.BackColor = global::System.Drawing.Color.Silver;
			this.stopBtn.FlatAppearance.BorderSize = 0;
			this.stopBtn.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.stopBtn.Location = new global::System.Drawing.Point(237, 182);
			this.stopBtn.Name = "stopBtn";
			this.stopBtn.Size = new global::System.Drawing.Size(111, 24);
			this.stopBtn.TabIndex = 2;
			this.stopBtn.TabStop = false;
			this.stopBtn.Text = "stop";
			this.stopBtn.UseVisualStyleBackColor = false;
			this.stopBtn.Click += new global::System.EventHandler(this.stopBtn_Click);
			this.comboBox1.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[]
			{
				"1",
				"2"
			});
			this.comboBox1.Location = new global::System.Drawing.Point(6, 19);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new global::System.Drawing.Size(207, 21);
			this.comboBox1.TabIndex = 3;
			this.comboBox1.TabStop = false;
			this.comboBox1.DropDown += new global::System.EventHandler(this.comboBox1_DropDown);
			this.comboBox1.SelectedIndexChanged += new global::System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.groupBox1.Controls.Add(this.viewAll);
			this.groupBox1.Controls.Add(this.comboBox1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.ForeColor = global::System.Drawing.SystemColors.AppWorkspace;
			this.groupBox1.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(219, 47);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Target Window";
			this.groupBox1.Paint += new global::System.Windows.Forms.PaintEventHandler(this.PaintCustomGroupBox);
			this.viewAll.AutoSize = true;
			this.viewAll.ForeColor = global::System.Drawing.Color.FromArgb(120, 120, 120);
			this.viewAll.Location = new global::System.Drawing.Point(127, -1);
			this.viewAll.Margin = new global::System.Windows.Forms.Padding(6, 3, 3, 3);
			this.viewAll.Name = "viewAll";
			this.viewAll.Size = new global::System.Drawing.Size(89, 17);
			this.viewAll.TabIndex = 4;
			this.viewAll.TabStop = false;
			this.viewAll.Text = "All Processes";
			this.viewAll.UseVisualStyleBackColor = true;
			this.viewAll.CheckedChanged += new global::System.EventHandler(this.viewAll_CheckedChanged);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(122, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(16, 13);
			this.label2.TabIndex = 5;
			this.label2.Text = "   ";
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.SimpleDelayInput4);
			this.groupBox2.Controls.Add(this.SimpleDelayInput3);
			this.groupBox2.Controls.Add(this.SimpleDelayInput2);
			this.groupBox2.Controls.Add(this.clearInput4);
			this.groupBox2.Controls.Add(this.SimpleDelayInput1);
			this.groupBox2.Controls.Add(this.keystrokeInput4);
			this.groupBox2.Controls.Add(this.clearInput3);
			this.groupBox2.Controls.Add(this.keystrokeInput3);
			this.groupBox2.Controls.Add(this.clearInput2);
			this.groupBox2.Controls.Add(this.keystrokeInput2);
			this.groupBox2.Controls.Add(this.clearInput1);
			this.groupBox2.Controls.Add(this.keystrokeInput1);
			this.groupBox2.ForeColor = global::System.Drawing.SystemColors.AppWorkspace;
			this.groupBox2.Location = new global::System.Drawing.Point(12, 66);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new global::System.Drawing.Size(219, 140);
			this.groupBox2.TabIndex = 5;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Key (Non Movement)";
			this.groupBox2.Paint += new global::System.Windows.Forms.PaintEventHandler(this.PaintCustomGroupBox);
			this.label1.AutoSize = true;
			this.label1.ForeColor = global::System.Drawing.Color.FromArgb(120, 120, 120);
			this.label1.Location = new global::System.Drawing.Point(155, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(56, 13);
			this.label1.TabIndex = 4;
			this.label1.Text = "Delay (ms)";
			this.SimpleDelayInput4.Location = new global::System.Drawing.Point(102, 111);
			global::System.Windows.Forms.NumericUpDown simpleDelayInput = this.SimpleDelayInput4;
			int[] array = new int[4];
			array[0] = 1410065407;
			array[1] = 2;
			simpleDelayInput.Maximum = new decimal(array);
			this.SimpleDelayInput4.Name = "SimpleDelayInput4";
			this.SimpleDelayInput4.Size = new global::System.Drawing.Size(109, 20);
			this.SimpleDelayInput4.TabIndex = 3;
			this.SimpleDelayInput4.Tag = "3";
			this.SimpleDelayInput4.ValueChanged += new global::System.EventHandler(this.SimpleDelayInput_ValueChanged);
			this.SimpleDelayInput3.Location = new global::System.Drawing.Point(102, 81);
			global::System.Windows.Forms.NumericUpDown simpleDelayInput2 = this.SimpleDelayInput3;
			int[] array2 = new int[4];
			array2[0] = 1410065407;
			array2[1] = 2;
			simpleDelayInput2.Maximum = new decimal(array2);
			this.SimpleDelayInput3.Name = "SimpleDelayInput3";
			this.SimpleDelayInput3.Size = new global::System.Drawing.Size(109, 20);
			this.SimpleDelayInput3.TabIndex = 2;
			this.SimpleDelayInput3.Tag = "2";
			this.SimpleDelayInput3.ValueChanged += new global::System.EventHandler(this.SimpleDelayInput_ValueChanged);
			this.SimpleDelayInput2.Location = new global::System.Drawing.Point(102, 51);
			global::System.Windows.Forms.NumericUpDown simpleDelayInput3 = this.SimpleDelayInput2;
			int[] array3 = new int[4];
			array3[0] = 1410065407;
			array3[1] = 2;
			simpleDelayInput3.Maximum = new decimal(array3);
			this.SimpleDelayInput2.Name = "SimpleDelayInput2";
			this.SimpleDelayInput2.Size = new global::System.Drawing.Size(109, 20);
			this.SimpleDelayInput2.TabIndex = 1;
			this.SimpleDelayInput2.Tag = "1";
			this.SimpleDelayInput2.ValueChanged += new global::System.EventHandler(this.SimpleDelayInput_ValueChanged);
			this.clearInput4.BackColor = global::System.Drawing.Color.DarkGray;
			this.clearInput4.FlatAppearance.BorderColor = global::System.Drawing.SystemColors.Highlight;
			this.clearInput4.FlatAppearance.BorderSize = 0;
			this.clearInput4.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clearInput4.ForeColor = global::System.Drawing.SystemColors.ActiveCaptionText;
			this.clearInput4.Location = new global::System.Drawing.Point(57, 111);
			this.clearInput4.Name = "clearInput4";
			this.clearInput4.Size = new global::System.Drawing.Size(39, 20);
			this.clearInput4.TabIndex = 2;
			this.clearInput4.TabStop = false;
			this.clearInput4.Tag = "3";
			this.clearInput4.Text = "Clear";
			this.clearInput4.UseVisualStyleBackColor = false;
			this.clearInput4.Click += new global::System.EventHandler(this.clearInput_Click);
			this.SimpleDelayInput1.Location = new global::System.Drawing.Point(102, 21);
			global::System.Windows.Forms.NumericUpDown simpleDelayInput4 = this.SimpleDelayInput1;
			int[] array4 = new int[4];
			array4[0] = 1410065407;
			array4[1] = 2;
			simpleDelayInput4.Maximum = new decimal(array4);
			this.SimpleDelayInput1.Name = "SimpleDelayInput1";
			this.SimpleDelayInput1.Size = new global::System.Drawing.Size(109, 20);
			this.SimpleDelayInput1.TabIndex = 0;
			this.SimpleDelayInput1.Tag = "0";
			this.SimpleDelayInput1.ValueChanged += new global::System.EventHandler(this.SimpleDelayInput_ValueChanged);
			this.keystrokeInput4.BackColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.keystrokeInput4.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.keystrokeInput4.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.keystrokeInput4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.keystrokeInput4.ForeColor = global::System.Drawing.Color.White;
			this.keystrokeInput4.Location = new global::System.Drawing.Point(9, 111);
			this.keystrokeInput4.Name = "keystrokeInput4";
			this.keystrokeInput4.Size = new global::System.Drawing.Size(43, 20);
			this.keystrokeInput4.TabIndex = 1;
			this.keystrokeInput4.TabStop = false;
			this.keystrokeInput4.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.keystrokeInput4.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.KeystrokeInput4_KeyDown);
			this.clearInput3.BackColor = global::System.Drawing.Color.DarkGray;
			this.clearInput3.FlatAppearance.BorderColor = global::System.Drawing.SystemColors.Highlight;
			this.clearInput3.FlatAppearance.BorderSize = 0;
			this.clearInput3.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clearInput3.ForeColor = global::System.Drawing.SystemColors.ActiveCaptionText;
			this.clearInput3.Location = new global::System.Drawing.Point(57, 81);
			this.clearInput3.Name = "clearInput3";
			this.clearInput3.Size = new global::System.Drawing.Size(39, 20);
			this.clearInput3.TabIndex = 2;
			this.clearInput3.TabStop = false;
			this.clearInput3.Tag = "2";
			this.clearInput3.Text = "Clear";
			this.clearInput3.UseVisualStyleBackColor = false;
			this.clearInput3.Click += new global::System.EventHandler(this.clearInput_Click);
			this.keystrokeInput3.BackColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.keystrokeInput3.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.keystrokeInput3.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.keystrokeInput3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.keystrokeInput3.ForeColor = global::System.Drawing.Color.White;
			this.keystrokeInput3.Location = new global::System.Drawing.Point(9, 81);
			this.keystrokeInput3.Name = "keystrokeInput3";
			this.keystrokeInput3.Size = new global::System.Drawing.Size(43, 20);
			this.keystrokeInput3.TabIndex = 1;
			this.keystrokeInput3.TabStop = false;
			this.keystrokeInput3.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.keystrokeInput3.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.KeystrokeInput3_KeyDown);
			this.clearInput2.BackColor = global::System.Drawing.Color.DarkGray;
			this.clearInput2.FlatAppearance.BorderColor = global::System.Drawing.SystemColors.Highlight;
			this.clearInput2.FlatAppearance.BorderSize = 0;
			this.clearInput2.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clearInput2.ForeColor = global::System.Drawing.SystemColors.ActiveCaptionText;
			this.clearInput2.Location = new global::System.Drawing.Point(57, 51);
			this.clearInput2.Name = "clearInput2";
			this.clearInput2.Size = new global::System.Drawing.Size(39, 20);
			this.clearInput2.TabIndex = 2;
			this.clearInput2.TabStop = false;
			this.clearInput2.Tag = "1";
			this.clearInput2.Text = "Clear";
			this.clearInput2.UseVisualStyleBackColor = false;
			this.clearInput2.Click += new global::System.EventHandler(this.clearInput_Click);
			this.keystrokeInput2.BackColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
			this.keystrokeInput2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.keystrokeInput2.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.keystrokeInput2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8f);
			this.keystrokeInput2.ForeColor = global::System.Drawing.Color.White;
			this.keystrokeInput2.Location = new global::System.Drawing.Point(9, 51);
			this.keystrokeInput2.Name = "keystrokeInput2";
			this.keystrokeInput2.Size = new global::System.Drawing.Size(43, 20);
			this.keystrokeInput2.TabIndex = 1;
			this.keystrokeInput2.TabStop = false;
			this.keystrokeInput2.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.keystrokeInput2.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.KeystrokeInput2_KeyDown);
			this.clearInput1.BackColor = global::System.Drawing.Color.DarkGray;
			this.clearInput1.FlatAppearance.BorderColor = global::System.Drawing.SystemColors.Highlight;
			this.clearInput1.FlatAppearance.BorderSize = 0;
			this.clearInput1.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clearInput1.ForeColor = global::System.Drawing.SystemColors.ActiveCaptionText;
			this.clearInput1.Location = new global::System.Drawing.Point(57, 21);
			this.clearInput1.Name = "clearInput1";
			this.clearInput1.Size = new global::System.Drawing.Size(39, 20);
			this.clearInput1.TabIndex = 2;
			this.clearInput1.TabStop = false;
			this.clearInput1.Tag = "0";
			this.clearInput1.Text = "Clear";
			this.clearInput1.UseVisualStyleBackColor = false;
			this.clearInput1.Click += new global::System.EventHandler(this.clearInput_Click);
			this.recordBtn.BackColor = global::System.Drawing.SystemColors.ControlLight;
			this.recordBtn.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.recordBtn.FlatAppearance.BorderSize = 0;
			this.recordBtn.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.recordBtn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 6.25f);
			this.recordBtn.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.recordBtn.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.recordBtn.Location = new global::System.Drawing.Point(291, 8);
			this.recordBtn.Name = "recordBtn";
			this.recordBtn.Size = new global::System.Drawing.Size(57, 21);
			this.recordBtn.TabIndex = 7;
			this.recordBtn.TabStop = false;
			this.recordBtn.Text = "Record";
			this.recordBtn.UseVisualStyleBackColor = false;
			this.recordBtn.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.recordBtn_KeyDown);
			this.recordBtn.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.recordBtn_Click);
			this.clearMacroBtn.BackColor = global::System.Drawing.SystemColors.ControlLight;
			this.clearMacroBtn.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.clearMacroBtn.FlatAppearance.BorderSize = 0;
			this.clearMacroBtn.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clearMacroBtn.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 6.25f);
			this.clearMacroBtn.ForeColor = global::System.Drawing.SystemColors.ControlText;
			this.clearMacroBtn.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.clearMacroBtn.Location = new global::System.Drawing.Point(237, 8);
			this.clearMacroBtn.Name = "clearMacroBtn";
			this.clearMacroBtn.Size = new global::System.Drawing.Size(48, 21);
			this.clearMacroBtn.TabIndex = 7;
			this.clearMacroBtn.TabStop = false;
			this.clearMacroBtn.Text = "Clear";
			this.clearMacroBtn.UseVisualStyleBackColor = false;
			this.clearMacroBtn.Click += new global::System.EventHandler(this.clearMacroBtn_Click);
			this.statusPanel.AutoSize = true;
			this.statusPanel.Location = new global::System.Drawing.Point(12, 207);
			this.statusPanel.Margin = new global::System.Windows.Forms.Padding(0);
			this.statusPanel.Name = "statusPanel";
			this.statusPanel.Size = new global::System.Drawing.Size(115, 15);
			this.statusPanel.TabIndex = 1;
			this.grid.BackgroundColor = global::System.Drawing.Color.FromArgb(50, 50, 50);
			this.grid.CellBorderStyle = global::System.Windows.Forms.DataGridViewCellBorderStyle.None;
			this.grid.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grid.EditMode = global::System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
			this.grid.Location = new global::System.Drawing.Point(237, 33);
			this.grid.Name = "grid";
			this.grid.Size = new global::System.Drawing.Size(222, 145);
			this.grid.TabIndex = 10;
			this.grid.CellBeginEdit += new global::System.Windows.Forms.DataGridViewCellCancelEventHandler(this.grid_CellBeginEdit);
			this.grid.CellEndEdit += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellEndEdit);
			this.grid.CellFormatting += new global::System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grid_CellFormatting);
			this.grid.CellMouseDoubleClick += new global::System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grid_CellMouseDoubleClick);
			this.grid.EditingControlShowing += new global::System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.grid_EditingControlShowing);
			this.grid.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.grid_KeyDown);
			this.recordedOnlyCheckBox1.AutoSize = true;
			this.recordedOnlyCheckBox1.ForeColor = global::System.Drawing.Color.Gray;
			this.recordedOnlyCheckBox1.Location = new global::System.Drawing.Point(362, 12);
			this.recordedOnlyCheckBox1.Name = "recordedOnlyCheckBox1";
			this.recordedOnlyCheckBox1.Size = new global::System.Drawing.Size(97, 17);
			this.recordedOnlyCheckBox1.TabIndex = 11;
			this.recordedOnlyCheckBox1.Text = "Recorded Only";
			this.recordedOnlyCheckBox1.UseVisualStyleBackColor = true;
			this.recordedOnlyCheckBox1.CheckedChanged += new global::System.EventHandler(this.recordedOnlyCheckBox1_CheckedChanged);
			this.macroBindingSource.DataSource = typeof(global::VirtualKeyboard.Macro);
			this.label3.AutoSize = true;
			this.label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 6.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label3.ForeColor = global::System.Drawing.Color.DimGray;
			this.label3.Location = new global::System.Drawing.Point(394, 211);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(0, 12);
			this.label3.TabIndex = 12;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.FromArgb(30, 30, 30);
			base.ClientSize = new global::System.Drawing.Size(470, 232);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.recordedOnlyCheckBox1);
			base.Controls.Add(this.grid);
			base.Controls.Add(this.clearMacroBtn);
			base.Controls.Add(this.recordBtn);
			base.Controls.Add(this.stopBtn);
			base.Controls.Add(this.startBtn);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.statusPanel);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "Form1";
			this.Text = "RF Clicker";
			base.Load += new global::System.EventHandler(this.Form1_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput4).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput3).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput2).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.SimpleDelayInput1).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.grid).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.macroBindingSource).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400001A RID: 26
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400001B RID: 27
		private global::System.Windows.Forms.Button startBtn;

		// Token: 0x0400001C RID: 28
		private global::System.Windows.Forms.TextBox keystrokeInput1;

		// Token: 0x0400001D RID: 29
		private global::System.Windows.Forms.Button stopBtn;

		// Token: 0x0400001E RID: 30
		private global::System.ComponentModel.BackgroundWorker backgroundWorker1;

		// Token: 0x0400001F RID: 31
		private global::System.Windows.Forms.ComboBox comboBox1;

		// Token: 0x04000020 RID: 32
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000021 RID: 33
		private global::System.Windows.Forms.CheckBox viewAll;

		// Token: 0x04000022 RID: 34
		private global::System.Windows.Forms.GroupBox groupBox2;

		// Token: 0x04000023 RID: 35
		private global::System.Windows.Forms.TextBox keystrokeInput3;

		// Token: 0x04000024 RID: 36
		private global::System.Windows.Forms.TextBox keystrokeInput2;

		// Token: 0x04000025 RID: 37
		private global::System.Windows.Forms.NumericUpDown SimpleDelayInput3;

		// Token: 0x04000026 RID: 38
		private global::System.Windows.Forms.NumericUpDown SimpleDelayInput2;

		// Token: 0x04000027 RID: 39
		private global::System.Windows.Forms.NumericUpDown SimpleDelayInput1;

		// Token: 0x04000028 RID: 40
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000029 RID: 41
		private global::System.Windows.Forms.Button recordBtn;

		// Token: 0x0400002A RID: 42
		private global::System.Windows.Forms.NumericUpDown SimpleDelayInput4;

		// Token: 0x0400002B RID: 43
		private global::System.Windows.Forms.TextBox keystrokeInput4;

		// Token: 0x0400002C RID: 44
		private global::System.Windows.Forms.Button clearMacroBtn;

		// Token: 0x0400002D RID: 45
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400002E RID: 46
		private global::System.Windows.Forms.FlowLayoutPanel statusPanel;

		// Token: 0x0400002F RID: 47
		private global::System.Windows.Forms.BindingSource macroBindingSource;

		// Token: 0x04000030 RID: 48
		private global::System.Windows.Forms.DataGridView grid;

		// Token: 0x04000031 RID: 49
		private global::System.Windows.Forms.CheckBox recordedOnlyCheckBox1;

		// Token: 0x04000032 RID: 50
		private global::System.Windows.Forms.Button clearInput4;

		// Token: 0x04000033 RID: 51
		private global::System.Windows.Forms.Button clearInput3;

		// Token: 0x04000034 RID: 52
		private global::System.Windows.Forms.Button clearInput2;

		// Token: 0x04000035 RID: 53
		private global::System.Windows.Forms.Button clearInput1;

		// Token: 0x04000036 RID: 54
		private global::System.Windows.Forms.Label label3;
	}
}
