using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MazeGame
{
    public class MainMenuForm : Form
    {
        MazeData data;

        public MainMenuForm(MazeData d)
        {
            data = d;
            Text = "LABEE - Cyber Maze";
            Width = 450;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;

            Label lblTitle = new Label
            {
                Text = "LABEE",
                Font = new Font("Consolas", 36, FontStyle.Bold),
                ForeColor = UIStyle.AccentColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(450, 80),
                Top = 30,
                BackColor = Color.Transparent
            };

            Button btnNew = new Button { Text = "НОВА ГРА", Left = 100, Top = 150, Width = 250, Height = 45 };
            Button btnContinue = new Button { Text = "ПРОДОВЖИТИ", Left = 100, Top = 210, Width = 250, Height = 45 };

            UIStyle.ApplyButtonStyle(btnNew);
            UIStyle.ApplyButtonStyle(btnContinue);

            btnNew.Click += (s, e) => {
                this.Hide();
                new FormMapEditor(data).ShowDialog();
                this.Show();
            };

            Controls.Add(lblTitle);
            Controls.Add(btnNew);
            Controls.Add(btnContinue);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                Color.FromArgb(20, 20, 25), Color.FromArgb(40, 40, 60), 45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}