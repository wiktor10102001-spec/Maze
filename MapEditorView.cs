using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace MazeGame
{
    public class MapEditorView : UserControl
    {
        MainForm main;
        MazeData data;
        const int CELL = 30, WALL = 6, OFFSET = 80;

        public MapEditorView(MainForm m, MazeData d)
        {
            main = m; data = d;
            DoubleBuffered = true;
            BackColor = UIStyle.BackColor;

            // Кнопка ДАЛІ
            Button btnNext = new Button { Text = "ДАЛІ →", Left = 600, Top = 150, Width = 150, Height = 50 };
            UIStyle.ApplyButtonStyle(btnNext);
            btnNext.Click += (s, e) => {
                if (CheckMaze()) main.ShowView(new ItemEditorView(main, data));
            };

            // Кнопка RANDOM
            Button btnRnd = new Button { Text = "RANDOM 🎲", Left = 600, Top = 80, Width = 150, Height = 50 };
            UIStyle.ApplyButtonStyle(btnRnd);
            btnRnd.Click += (s, e) => { Randomize(); Invalidate(); };

            // Кнопка НАЗАД (в меню)
            Button btnBack = new Button { Text = "← НАЗАД", Left = 600, Top = 480, Width = 150, Height = 50 };
            UIStyle.ApplyButtonStyle(btnBack);
            btnBack.BackColor = Color.FromArgb(70, 40, 40); // Трохи червонуватий відтінок
            btnBack.Click += (s, e) => main.ShowView(new MenuView(main, data));

            this.Controls.Add(btnNext);
            this.Controls.Add(btnRnd);
            this.Controls.Add(btnBack);

            this.MouseClick += (s, e) => { HandleClick(e.Location); Invalidate(); };
        }

        // ... методи Randomize, Generate, HandleClick, CheckMaze, OnPaint залишаються такими ж ...
        // (див. попередній код MapEditorView)

        private void Randomize()
        {
            Random rnd = new Random();
            for (int i = 0; i <= MazeData.Cells; i++)
                for (int j = 0; j < MazeData.Cells; j++) data.VerticalWalls[i, j] = true;
            for (int i = 0; i < MazeData.Cells; i++)
                for (int j = 0; j <= MazeData.Cells; j++) data.HorizontalWalls[i, j] = true;

            bool[,] visited = new bool[MazeData.Cells, MazeData.Cells];
            Generate(0, 0, visited, rnd);

            data.HorizontalWalls[rnd.Next(10), 0] = false;
            data.HorizontalWalls[rnd.Next(10), 10] = false;
            data.VerticalWalls[0, rnd.Next(10)] = false;
            data.VerticalWalls[10, rnd.Next(10)] = false;
        }

        private void Generate(int x, int y, bool[,] v, Random r)
        {
            v[x, y] = true;
            int[] d = { 0, 1, 2, 3 };
            for (int i = 0; i < 4; i++) { int j = r.Next(4); int t = d[i]; d[i] = d[j]; d[j] = t; }
            foreach (int i in d)
            {
                int nx = x, ny = y;
                if (i == 0) ny--; else if (i == 1) nx++; else if (i == 2) ny++; else if (i == 3) nx--;
                if (nx >= 0 && nx < 10 && ny >= 0 && ny < 10 && !v[nx, ny])
                {
                    if (i == 0) data.HorizontalWalls[x, y] = false;
                    else if (i == 1) data.VerticalWalls[x + 1, y] = false;
                    else if (i == 2) data.HorizontalWalls[x, y + 1] = false;
                    else if (i == 3) data.VerticalWalls[x, y] = false;
                    Generate(nx, ny, v, r);
                }
            }
        }

        private void HandleClick(Point p)
        {
            for (int x = 0; x <= 10; x++)
                for (int y = 0; y < 10; y++)
                {
                    Rectangle r = new Rectangle(OFFSET + x * (CELL + WALL) - WALL - 2, OFFSET + y * (CELL + WALL), WALL + 4, CELL);
                    if (r.Contains(p)) { data.VerticalWalls[x, y] = !data.VerticalWalls[x, y]; return; }
                }
            for (int y = 0; y <= 10; y++)
                for (int x = 0; x < 10; x++)
                {
                    Rectangle r = new Rectangle(OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL) - WALL - 2, CELL, WALL + 4);
                    if (r.Contains(p)) { data.HorizontalWalls[x, y] = !data.HorizontalWalls[x, y]; return; }
                }
        }

        private bool CheckMaze()
        {
            int t = 0, b = 0, l = 0, r = 0;
            for (int i = 0; i < 10; i++)
            {
                if (!data.HorizontalWalls[i, 0]) t++;
                if (!data.HorizontalWalls[i, 10]) b++;
                if (!data.VerticalWalls[0, i]) l++;
                if (!data.VerticalWalls[10, i]) r++;
            }
            if (t != 1 || b != 1 || l != 1 || r != 1) { MessageBox.Show("Треба по 1 виходу з кожного боку!"); return false; }
            return true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush b = new SolidBrush(UIStyle.AccentColor);
            for (int y = 0; y < 10; y++)
                for (int x = 0; x < 10; x++)
                    g.FillRectangle(new SolidBrush(UIStyle.GridColor), OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL), CELL, CELL);

            for (int y = 0; y <= 10; y++)
                for (int x = 0; x <= 10; x++)
                {
                    if (x <= 10 && y < 10 && data.VerticalWalls[x, y])
                        g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL), WALL, CELL);
                    if (x < 10 && y <= 10 && data.HorizontalWalls[x, y])
                        g.FillRectangle(b, OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL) - WALL, CELL, WALL);

                    bool c = false;
                    if (x <= 10 && y < 10 && data.VerticalWalls[x, y]) c = true;
                    if (x <= 10 && y > 0 && data.VerticalWalls[x, y - 1]) c = true;
                    if (x < 10 && y <= 10 && data.HorizontalWalls[x, y]) c = true;
                    if (x > 0 && y <= 10 && data.HorizontalWalls[x - 1, y]) c = true;
                    if (c) g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL) - WALL, WALL, WALL);
                }
        }
    }
}