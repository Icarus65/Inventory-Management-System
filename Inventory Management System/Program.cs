using Inventory_Management_System.GUI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var mainAppForm = new Form
            {
                Text = "Inventory Management System",
                Size = new Size(1400, 850),
                StartPosition = FormStartPosition.CenterScreen,
                MinimumSize = new Size(1200, 700),
                Icon = SystemIcons.Application,
                WindowState = FormWindowState.Maximized
            };

            var mainForm = new MainForm
            {
                Dock = DockStyle.Fill
            };

            mainAppForm.Controls.Add(mainForm);

            Application.Run(mainAppForm);
        }
    }
}