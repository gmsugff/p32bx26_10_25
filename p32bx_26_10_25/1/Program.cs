using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int MessageBox(IntPtr hWnd, String text, String caption, uint type);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Меня зовут B.", "Информация о себе", 0);
        MessageBox(IntPtr.Zero, "Я f шт.", "Информация о себе", 0);
        MessageBox(IntPtr.Zero, "Я б.", "Информация о себе", 0);
    }
}