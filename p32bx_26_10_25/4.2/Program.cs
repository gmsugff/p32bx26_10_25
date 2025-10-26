using System;
using System.Runtime.InteropServices;

class StyleChanger
{
    [DllImport("user32.dll")]
    static extern IntPtr FindWindow(string className, string windowName);

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    const int GWL_STYLE = -16;
    const uint WS_SIZEBOX = 0x00040000; // Размерная рамка

    public static void DisableResize(string windowTitle)
    {
        IntPtr hWnd = FindWindow(null, windowTitle);
        if (hWnd != IntPtr.Zero)
        {
            uint style = GetWindowLong(hWnd, GWL_STYLE);
            style &= ~WS_SIZEBOX; // отключить изменение размера
            SetWindowLong(hWnd, GWL_STYLE, style);
        }
        else
        {
            Console.WriteLine("Окно не найдено");
        }
    }
}