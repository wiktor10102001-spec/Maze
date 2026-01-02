using System;
using System.Windows.Forms;

namespace MazeGame
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MazeData data = new MazeData();
            Application.Run(new MainMenuForm(data));
        }
    }
}
