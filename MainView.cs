using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MazeGame
{
    public class MenuView : UserControl
    {
        MainForm main;
        MazeData data;

        public MenuView(MainForm m, MazeData d)
        {
            main = m; data = d;
            DoubleBuffered = true;

            Label lbl = new Label
            {
                Text = "LABEE",
                Font = new Font("Consolas", 50, FontStyle.Bold),
                ForeColor = UIStyle.AccentColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(850, 150),
                Top = 50,
                BackColor = Color.Transparent
            };

            Button btnNew = new Button { Text = "НОВА ГРА", Left = 300, Top = 250, Width = 250, Height = 50 };
            UIStyle.ApplyButtonStyle(btnNew);
            btnNew.Click += (s, e) => main.ShowView(new MapEditorView(main, data));

            this.Controls.Add(lbl);
            this.Controls.Add(btnNew);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(20, 20, 25), Color.FromArgb(40, 40, 60), 45f))
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}