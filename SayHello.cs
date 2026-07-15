#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//---------------------------------------------
// SayHello.cs (c) 2006 by Charles Petzold
//---------------------------------------------
using System;
using System.Windows;

namespace Petzold.SayHello
{
    class SayHello
    {
        [STAThread]
        public static void Main()
        {
            Window win = new Window();
            win.Title = "Say Hello";
            win.Show();

            Application app = new Application();
            app.Run();
        }
    }
}
