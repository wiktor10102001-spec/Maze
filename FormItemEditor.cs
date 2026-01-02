using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public class FormItemEditor : Form
    {
        MazeData data;
        const int CELL = 30, WALL = 6, OFFSET = 60;
        string selectedSymbol = null;
        Panel pnlToolbox;

        public FormItemEditor(MazeData d)
        {
            data = d;
            Text = "Розстановка артефактів";
            Size = new Size(800, 600);
            BackColor = UIStyle.BackColor;
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;

            pnlToolbox = new Panel { Left = 520, Top = OFFSET, Width = 220, Height = 400, BackColor = Color.Transparent };
            string[] symbols = { "▲", "◈", "⚔", "🛡", "⚙", "7", "8", "9", "⚡" };

            int x = 0, y = 0;
            foreach (var s in symbols)
            {
                Button b = new Button { Text = s, Width = 60, Height = 60, Left = x, Top = y, Font = new Font("Segoe UI", 18) };
                UIStyle.ApplyButtonStyle(b);
                b.Click += (snd, _) => selectedSymbol = ((Button)snd).Text;
                pnlToolbox.Controls.Add(b);
                x += 65; if (x > 130) { x = 0; y += 65; }
            }
            Controls.Add(pnlToolbox);
            MouseClick += (s, e) => { /* ваша логіка кліку */ Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Малювання аналогічне FormMapEditor, але з додаванням:
            // if (data.Items[x,y] != null) g.DrawString(...) кольором UIStyle.AccentColor
        }
    }
}