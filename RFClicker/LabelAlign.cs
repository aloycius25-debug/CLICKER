using System;
using System.Drawing;
using System.Windows.Forms;

namespace RFClicker
{
	// Token: 0x02000010 RID: 16
	internal class LabelAlign : Label
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000538D File Offset: 0x0000358D
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000539C File Offset: 0x0000359C
		public bool RightAlignment
		{
			get
			{
				return (this.flags & TextFormatFlags.Right) == TextFormatFlags.Right;
			}
			set
			{
				if (value)
				{
					this.flags = (this.flags |= TextFormatFlags.Right);
				}
				else
				{
					this.flags = (this.flags &= ~TextFormatFlags.Right);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000053E3 File Offset: 0x000035E3
		public void NoPaddingLabel()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000053E5 File Offset: 0x000035E5
		protected override void OnPaint(PaintEventArgs e)
		{
			TextRenderer.DrawText(e.Graphics, this.Text, this.Font, base.ClientRectangle, this.ForeColor, Color.Transparent, this.flags);
		}

		// Token: 0x0400005E RID: 94
		private TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
	}
}
