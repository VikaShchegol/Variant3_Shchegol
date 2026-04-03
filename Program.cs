using System;
using System.Windows.Forms;
using Variant3_Shchegol;

namespace Variant3_Shchegol
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}