using System;
using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public class GameView : UserControl
    {
        MainForm main;
        MazeData data;
        const int CELL = 22, WALL = 4, OFFSET = 50;

        public GameView(MainForm m, MazeData d)
        {
            main = m; data = d;
            DoubleBuffered = true;
            BackColor = UIStyle.BackColor;

            Button btnExit = new Button
            {
                Text = "ВИХІД В МЕНЮ",
                Left = 325,
                Top = 480,
                Width = 200,
                Height = 45
            };
            UIStyle.ApplyButtonStyle(btnExit);
            btnExit.Click += (s, e) => main.ShowView(new MenuView(main, data));

            this.Controls.Add(btnExit);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.DrawString("ВАШ ЛАБІРИНТ", new Font("Consolas", 12, FontStyle.Bold), Brushes.White, OFFSET, 20);
            DrawMaze(g, OFFSET, OFFSET + 30, data, false);

            g.DrawString("ЛАБІРИНТ СУПЕРНИКА", new Font("Consolas", 12, FontStyle.Bold), Brushes.White, OFFSET + 420, 20);
            DrawMaze(g, OFFSET + 420, OFFSET + 30, data, true);
        }

        void DrawMaze(Graphics g, int offX, int offY, MazeData d, bool hide)
        {
            Brush wallBrush = hide ? Brushes.Crimson : new SolidBrush(UIStyle.AccentColor);
            Brush cellBrush = new SolidBrush(UIStyle.GridColor);

            // Використовуємо шрифт для Emoji
            using (Font emojiFont = new Font("Segoe UI Emoji", 10))
            {
                for (int y = 0; y < 10; y++)
                    for (int x = 0; x < 10; x++)
                    {
                        int px = offX + x * (CELL + WALL);
                        int py = offY + y * (CELL + WALL);
                        g.FillRectangle(cellBrush, px, py, CELL, CELL);

                        if (!hide && d.Items[x, y] != null)
                            g.DrawString(d.Items[x, y], emojiFont, Brushes.White, px - 1, py + 2);
                    }
            }

            for (int y = 0; y <= 10; y++)
                for (int x = 0; x <= 10; x++)
                {
                    if (x <= 10 && y < 10 && d.VerticalWalls[x, y])
                        g.FillRectangle(wallBrush, offX + x * (CELL + WALL) - WALL, offY + y * (CELL + WALL), WALL, CELL);
                    if (x < 10 && y <= 10 && d.HorizontalWalls[x, y])
                        g.FillRectangle(wallBrush, offX + x * (CELL + WALL), offY + y * (CELL + WALL) - WALL, CELL, WALL);

                    bool c = (x <= 10 && y < 10 && d.VerticalWalls[x, y]) || (x <= 10 && y > 0 && d.VerticalWalls[x, y - 1]) || (x < 10 && y <= 10 && d.HorizontalWalls[x, y]) || (x > 0 && y <= 10 && d.HorizontalWalls[x - 1, y]);
                    if (c) g.FillRectangle(wallBrush, offX + x * (CELL + WALL) - WALL, offY + y * (CELL + WALL) - WALL, WALL, WALL);
                }
        }
    }
}