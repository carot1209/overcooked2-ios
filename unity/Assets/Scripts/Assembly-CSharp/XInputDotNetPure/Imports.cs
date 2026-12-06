using System;
using System.Runtime.InteropServices;

namespace XInputDotNetPure
{
	internal class Imports
	{
		public static uint XInputGamePadGetState(uint playerIndex, IntPtr state)
		{
			return 1167u;
		}

		public static void XInputGamePadSetState(uint playerIndex, float leftMotor, float rightMotor)
		{
		}
	}
}
