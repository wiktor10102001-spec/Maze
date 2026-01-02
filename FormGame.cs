using System;
using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public class FormGame : Form
    {
        MazeData data;
        const int CELL = 25; // Трохи менше, щоб влізло два поля
        const int WALL = 5;
        const int OFFSET = 50;

        public FormGame(MazeData d)
        {
            data = d;
            Text = "Labee - Бій у лабіринті";
            Width = 850;
            Height = 550;
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Малюємо поле гравця (з предметами)
            g.DrawString("ВАШЕ ПОЛЕ", Font, Brushes.Black, OFFSET, 20);
            DrawMaze(g, OFFSET, OFFSET, data, false);

            // Малюємо поле бота (приховане, без предметів)
            g.DrawString("ПОЛЕ СУПЕРНИКА", Font, Brushes.Black, OFFSET + 400, 20);
            DrawMaze(g, OFFSET + 400, OFFSET, data, true);
        }

        void DrawMaze(Graphics g, int offX, int offY, MazeData d, bool hideItems)
        {
            // 1. Клітинки
            for (int y = 0; y < MazeData.Cells; y++)
                for (int x = 0; x < MazeData.Cells; x++)
                {
                    int px = offX + x * (CELL + WALL);
                    int py = offY + y * (CELL + WALL);
                    g.FillRectangle(Brushes.White, px, py, CELL, CELL);

                    if (!hideItems && d.Items[x, y] != null)
                    {
                        using (Font f = new Font("Arial", 10, FontStyle.Bold))
                            g.DrawString(d.Items[x, y], f, Brushes.Blue, px + 2, py + 4);
                    }
                }

            // 2. Кути (фікс сірих квадратів)
            for (int y = 0; y <= MazeData.Cells; y++)
                for (int x = 0; x <= MazeData.Cells; x++)
                {
                    bool isWall = false;
                    if (x <= MazeData.Cells && y < MazeData.Cells && d.VerticalWalls[x, y]) isWall = true;
                    if (x <= MazeData.Cells && y > 0 && d.VerticalWalls[x, y - 1]) isWall = true;
                    if (x < MazeData.Cells && y <= MazeData.Cells && d.HorizontalWalls[x, y]) isWall = true;
                    if (x > 0 && y <= MazeData.Cells && d.HorizontalWalls[x - 1, y]) isWall = true;

                    if (isWall)
                        g.FillRectangle(Brushes.Black, offX + x * (CELL + WALL) - WALL, offY + y * (CELL + WALL) - WALL, WALL, WALL);
                }

            // 3. Стіни
            for (int y = 0; y < MazeData.Cells; y++)
                for (int x = 0; x <= MazeData.Cells; x++)
                    if (d.VerticalWalls[x, y])
                        g.FillRectangle(Brushes.Black, offX + x * (CELL + WALL) - WALL, offY + y * (CELL + WALL), WALL, CELL);

            for (int y = 0; y <= MazeData.Cells; y++)
                for (int x = 0; x < MazeData.Cells; x++)
                    if (d.HorizontalWalls[x, y])
                        g.FillRectangle(Brushes.Black, offX + x * (CELL + WALL), offY + y * (CELL + WALL) - WALL, CELL, WALL);

            // 4. Розмітка
            for (int i = 0; i < MazeData.Cells; i++)
            {
                g.DrawString(((char)('A' + i)).ToString(), Font, Brushes.Red, offX + i * (CELL + WALL) + 5, offY - 20);
                g.DrawString((i + 1).ToString(), Font, Brushes.Red, offX - 25, offY + i * (CELL + WALL) + 5);
            }
        }
    }
}