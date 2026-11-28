using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            using var form = new MainForm();
            if (args.Contains("--screenshot"))
            {
                string dir = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
                form.CaptureScreenshots(dir);
                return;
            }
            Application.Run(form);
        }
    }
}
