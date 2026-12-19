using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace VTuneHelper.Helpers
{
    internal static class MouseHelpers
    {
        internal enum MOUSEEVENTF : uint
        {
            MOVE = 0x0001,
            LEFTDOWN = 0x0002,
            LEFTUP = 0x0004,
            RIGHTDOWN = 0x0008,
            RIGHTUP = 0x0010,
            MIDDLEDOWN = 0x0020,
            MIDDLEUP = 0x0040,
            XDOWN = 0x0080,
            XUP = 0x0100,
            WHEEL = 0x0800,
            HWHEEL = 0x1000,
            VIRTUALDESK = 0x4000,
            ABSOLUTE = 0x8000
        }

        internal const uint INPUT_MOUSE = 0;
        //internal const uint MOUSEEVENTF_MOVE = 0x0001;
        //internal const uint MOUSEEVENTF_VIRTUALDESK = 0x4000;
        //internal const uint MOUSEEVENTF_ABSOLUTE = 0x8000;

        internal const int SM_CXVIRTUALSCREEN = 78;
        internal const int SM_CYVIRTUALSCREEN = 79;

        [StructLayout(LayoutKind.Sequential)]
        internal struct MOUSEINPUT
        {
            internal int dx;
            internal int dy;
            internal uint mouseData;
            internal uint dwFlags;
            internal uint time;
            internal IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct INPUT
        {
            internal uint type;
            internal MOUSEINPUT mi;
        }

        [DllImport("user32.dll")]
        internal static extern uint SendInput(uint nInputs, INPUT[] inputs, int cbSize);
        [DllImport("user32.dll")]
        internal static extern int GetSystemMetrics(int nIndex);

        internal static void MoveCursor(int x, int y)
        {
            int vWidth = Math.Max(1, GetSystemMetrics(SM_CXVIRTUALSCREEN));
            int vHeight = Math.Max(1, GetSystemMetrics(SM_CYVIRTUALSCREEN));

            int normX = (int)Math.Round(x * 65535.0 / (vWidth - 1));
            int normY = (int)Math.Round(y * 65535.0 / (vHeight - 1));

            INPUT[] input = new INPUT[1];
            input[0] = new INPUT();
            input[0].type = INPUT_MOUSE;
            input[0].mi = new MOUSEINPUT();
            input[0].mi.dx = normX;
            input[0].mi.dy = normY;
            input[0].mi.dwFlags = (uint)(MOUSEEVENTF.MOVE | MOUSEEVENTF.VIRTUALDESK | MOUSEEVENTF.ABSOLUTE);

            SendInput(1, input, Marshal.SizeOf<INPUT>());

        }

        internal static void SetMouseHeld()
        {
            INPUT[] input = new INPUT[1];
            input[0] = new INPUT();
            input[0].type = INPUT_MOUSE;
            input[0].mi = new MOUSEINPUT();
            input[0].mi.dwFlags = (uint)MOUSEEVENTF.LEFTDOWN;

            var r = SendInput(1, input, Marshal.SizeOf<INPUT>());
        }
        internal static void SetMouseReleased()
        {
            INPUT[] input = new INPUT[1];
            input[0] = new INPUT();
            input[0].type = INPUT_MOUSE;
            input[0].mi = new MOUSEINPUT();
            input[0].mi.dwFlags = (uint)MOUSEEVENTF.LEFTUP;
            SendInput(1, input, Marshal.SizeOf<INPUT>());
        }
    }
}
