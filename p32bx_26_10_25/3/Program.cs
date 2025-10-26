using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    static extern bool MessageBeep(uint uType);

    [DllImport("kernel32.dll")]
    static extern bool Beep(uint dwFreq, uint dwDuration);

    static void Main()
    {

        MessageBeep(0x00000000);
        Thread.Sleep(500);

    
        MessageBeep(0x00000030);
        Thread.Sleep(500);

        Beep(750, 300);
        Thread.Sleep(300);
        Beep(1000, 300);
        Thread.Sleep(300);
        Beep(500, 300);
    }
}
