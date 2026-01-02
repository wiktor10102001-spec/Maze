using System;
using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public class MainForm : Form
    {
        private MazeData data;

        public MainForm()
        {
            data = new MazeData();
            Text = "LABEE - Cyber Maze";
            Size = new Size(850, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Починаємо з головного меню
            ShowView(new MenuView(this, data));
        }

        public void ShowView(UserControl view)
        {
            this.Controls.Clear(); // Видаляємо старий інтерфейс
            view.Dock = DockStyle.Fill; // Розтягуємо на все вікно
            this.Controls.Add(view);
        }
    }
}