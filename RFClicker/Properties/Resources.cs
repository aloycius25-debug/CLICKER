using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace RFClicker.Properties
{
	// Token: 0x02000013 RID: 19
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x000055E6 File Offset: 0x000037E6
		internal Resources()
		{
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000055EE File Offset: 0x000037EE
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (Resources.resourceMan == null)
				{
					Resources.resourceMan = new ResourceManager("RFClicker.Properties.Resources", typeof(Resources).Assembly);
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000561A File Offset: 0x0000381A
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00005621 File Offset: 0x00003821
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00005629 File Offset: 0x00003829
		internal static Bitmap RecordDot_16x
		{
			get
			{
				return (Bitmap)Resources.ResourceManager.GetObject("RecordDot_16x", Resources.resourceCulture);
			}
		}

		// Token: 0x04000067 RID: 103
		private static ResourceManager resourceMan;

		// Token: 0x04000068 RID: 104
		private static CultureInfo resourceCulture;
	}
}
