using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public static class UIStyle
    {
        public static Color BackColor = Color.FromArgb(20, 20, 25);
        public static Color GridColor = Color.FromArgb(40, 40, 50);
        public static Color AccentColor = Color.FromArgb(0, 255, 200); // Неоновий
        public static Color TextColor = Color.White;
        public static Color ItemColor = Color.FromArgb(255, 200, 0); // Золотистий для предметів
        public static Color TooltipBack = Color.FromArgb(45, 45, 50);

        public static void ApplyButtonStyle(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(45, 45, 50);
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            b.MouseEnter += (s, e) => { b.BackColor = AccentColor; b.ForeColor = Color.Black; };
            b.MouseLeave += (s, e) => { b.BackColor = Color.FromArgb(45, 45, 50); b.ForeColor = Color.White; };
        }
    }
}