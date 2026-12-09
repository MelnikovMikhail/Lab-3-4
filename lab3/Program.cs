using System;
using System.Windows.Forms;

namespace LR3.GraphCoverage;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
