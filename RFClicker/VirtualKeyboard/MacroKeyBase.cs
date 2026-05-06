using System;
using System.Runtime.InteropServices;
using System.Text;

namespace VirtualKeyboard
{
	// Token: 0x02000009 RID: 9
	internal class MacroKeyBase
	{
		// Token: 0x06000052 RID: 82
		[DllImport("user32.dll")]
		private static extern short VkKeyScan(char keyChar);

		// Token: 0x06000053 RID: 83
		[DllImport("user32.dll")]
		private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);

		// Token: 0x06000054 RID: 84
		[DllImport("user32.dll")]
		private static extern bool GetKeyboardState(byte[] lpKeyState);

		// Token: 0x06000055 RID: 85
		[DllImport("user32.dll")]
		private static extern uint MapVirtualKey(uint uCode, uint uMapType);

		// Token: 0x06000056 RID: 86
		[DllImport("user32.dll")]
		private static extern IntPtr GetKeyboardLayout(uint idThread);

		// Token: 0x06000058 RID: 88 RVA: 0x00004A14 File Offset: 0x00002C14
		public string KeyToString(uint key)
		{
			byte[] lpKeyState = new byte[255];
			if (!MacroKeyBase.GetKeyboardState(lpKeyState))
			{
				return "";
			}
			uint wScanCode = MacroKeyBase.MapVirtualKey(key, 0U);
			IntPtr keyboardLayout = MacroKeyBase.GetKeyboardLayout(0U);
			StringBuilder stringBuilder = new StringBuilder();
			MacroKeyBase.ToUnicodeEx(key, wScanCode, lpKeyState, stringBuilder, 5, 0U, keyboardLayout);
			string result = stringBuilder.ToString();
			if (key >= 112U && key <= 123U)
			{
				int num = (int)(key - 111U);
				result = "F" + num;
			}
			else
			{
				switch (key)
				{
				case 9U:
					result = "TAB";
					break;
				case 13U:
					result = "ENTER";
					break;
				case 16U:
					result = "SHIFT";
					break;
				case 17U:
					result = "CTRL";
					break;
				case 18U:
					result = "ALT";
					break;
				case 32U:
					result = "SPACE";
					break;
				case 33U:
					result = "PAGEUP";
					break;
				case 34U:
					result = "PAGEDOWN";
					break;
				case 35U:
					result = "END";
					break;
				case 36U:
					result = "HOME";
					break;
				case 37U:
					result = "LEFT";
					break;
				case 38U:
					result = "UP";
					break;
				case 39U:
					result = "RIGHT";
					break;
				case 40U:
					result = "DOWN";
					break;
				case 41U:
					result = "SELECT";
					break;
				case 42U:
					result = "PRINT";
					break;
				case 43U:
					result = "EXECUTE";
					break;
				case 44U:
					result = "PRINTSCREEN";
					break;
				case 45U:
					result = "INSERT";
					break;
				case 46U:
					result = "DELETE";
					break;
				case 47U:
					result = "HELP";
					break;
				}
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004C1F File Offset: 0x00002E1F
		public int charToVirtualKey(char keyChar)
		{
			return (int)(MacroKeyBase.VkKeyScan(keyChar) & 255);
		}
	}
}
