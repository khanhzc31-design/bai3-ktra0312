using System;
using System.Windows.Forms;
using Bai3_HeThongMDI.Forms;

namespace Bai3_HeThongMDI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain());
        }
    }
}
