using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace MazeGame
{
    public class FormMapEditor : Form
    {
        MazeData data;
        const int CELL = 30;
        const int WALL = 6;
        const int OFFSET = 60;
        Button btnNext, btnRandom;

        public FormMapEditor(MazeData d)
        {
            data = d;
            Text = "Майстер Лабіринтів";
            Size = new Size(720, 650);
            DoubleBuffered = true;
            BackColor = UIStyle.BackColor;
            StartPosition = FormStartPosition.CenterScreen;

            btnNext = new Button { Text = "ДАЛІ →", Left = 520, Top = 150, Width = 140, Height = 45 };
            btnRandom = new Button { Text = "RANDOM 🎲", Left = 520, Top = 80, Width = 140, Height = 45 };

            UIStyle.ApplyButtonStyle(btnNext);
            UIStyle.ApplyButtonStyle(btnRandom);

            btnNext.Click += BtnNext_Click;
            btnRandom.Click += BtnRandom_Click;

            Controls.Add(btnNext);
            Controls.Add(btnRandom);

            MouseClick += FormMapEditor_MouseClick;
        }

        void BtnNext_Click(object sender, EventArgs e)
        {
            // 1. Перевірка виходів (по 1 на кожній стороні)
            int top = 0, bottom = 0, left = 0, right = 0;
            for (int i = 0; i < MazeData.Cells; i++)
            {
                if (!data.HorizontalWalls[i, 0]) top++;
                if (!data.HorizontalWalls[i, MazeData.Cells]) bottom++;
                if (!data.VerticalWalls[0, i]) left++;
                if (!data.VerticalWalls[MazeData.Cells, i]) right++;
            }

            if (top != 1 || bottom != 1 || left != 1 || right != 1)
            {
                MessageBox.Show("Помилка! Має бути рівно ОДИН вихід на кожній стороні.");
                return;
            }

            // 2. Перевірка прохідності
            if (!IsMazeConnected())
            {
                MessageBox.Show("Є замкнуті ділянки! Всі клітинки мають бути доступні.");
                return;
            }

            FormItemEditor editor = new FormItemEditor(data);
            editor.FormClosed += (s, e2) => this.Close();
            editor.Show();
        }

        void BtnRandom_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            // Закриваємо всі стіни
            for (int i = 0; i <= MazeData.Cells; i++)
                for (int j = 0; j < MazeData.Cells; j++)
                    data.VerticalWalls[i, j] = true;
            for (int i = 0; i < MazeData.Cells; i++)
                for (int j = 0; j <= MazeData.Cells; j++)
                    data.HorizontalWalls[i, j] = true;

            // Генеруємо лабіринт
            bool[,] visited = new bool[MazeData.Cells, MazeData.Cells];
            GenerateMaze(0, 0, visited, rnd);

            // Випадкові виходи
            data.HorizontalWalls[rnd.Next(MazeData.Cells), 0] = false;
            data.HorizontalWalls[rnd.Next(MazeData.Cells), MazeData.Cells] = false;
            data.VerticalWalls[0, rnd.Next(MazeData.Cells)] = false;
            data.VerticalWalls[MazeData.Cells, rnd.Next(MazeData.Cells)] = false;

            Invalidate();
        }

        void GenerateMaze(int x, int y, bool[,] visited, Random rnd)
        {
            visited[x, y] = true;
            int[] dirs = { 0, 1, 2, 3 };
            for (int i = 3; i > 0; i--) { int j = rnd.Next(i + 1); int t = dirs[i]; dirs[i] = dirs[j]; dirs[j] = t; }

            foreach (int dir in dirs)
            {
                int nx = x, ny = y;
                if (dir == 0) ny--; else if (dir == 1) nx++; else if (dir == 2) ny++; else if (dir == 3) nx--;

                if (nx >= 0 && nx < MazeData.Cells && ny >= 0 && ny < MazeData.Cells && !visited[nx, ny])
                {
                    if (dir == 0) data.HorizontalWalls[x, y] = false;
                    else if (dir == 1) data.VerticalWalls[x + 1, y] = false;
                    else if (dir == 2) data.HorizontalWalls[x, y + 1] = false;
                    else if (dir == 3) data.VerticalWalls[x, y] = false;
                    GenerateMaze(nx, ny, visited, rnd);
                }
            }
        }

        bool IsMazeConnected()
        {
            bool[,] visited = new bool[MazeData.Cells, MazeData.Cells];
            Queue<Point> q = new Queue<Point>();
            q.Enqueue(new Point(0, 0));
            visited[0, 0] = true;
            int count = 0;

            while (q.Count > 0)
            {
                var p = q.Dequeue(); count++;
                int x = p.X, y = p.Y;
                if (!data.VerticalWalls[x + 1, y]) TryMove(x + 1, y, visited, q);
                if (!data.VerticalWalls[x, y]) TryMove(x - 1, y, visited, q);
                if (!data.HorizontalWalls[x, y + 1]) TryMove(x, y + 1, visited, q);
                if (!data.HorizontalWalls[x, y]) TryMove(x, y - 1, visited, q);
            }
            return count == MazeData.Cells * MazeData.Cells;
        }

        void TryMove(int nx, int ny, bool[,] v, Queue<Point> q)
        {
            if (nx >= 0 && nx < MazeData.Cells && ny >= 0 && ny < MazeData.Cells && !v[nx, ny])
            { v[nx, ny] = true; q.Enqueue(new Point(nx, ny)); }
        }

        void FormMapEditor_MouseClick(object sender, MouseEventArgs e)
        {
            // Клік по вертикальних
            for (int x = 0; x <= MazeData.Cells; x++)
                for (int y = 0; y < MazeData.Cells; y++)
                {
                    Rectangle r = new Rectangle(OFFSET + x * (CELL + WALL) - WALL - 2, OFFSET + y * (CELL + WALL), WALL + 4, CELL);
                    if (r.Contains(e.Location)) { data.VerticalWalls[x, y] = !data.VerticalWalls[x, y]; Invalidate(); return; }
                }
            // Клік по горизонтальних
            for (int y = 0; y <= MazeData.Cells; y++)
                for (int x = 0; x < MazeData.Cells; x++)
                {
                    Rectangle r = new Rectangle(OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL) - WALL - 2, CELL, WALL + 4);
                    if (r.Contains(e.Location)) { data.HorizontalWalls[x, y] = !data.HorizontalWalls[x, y]; Invalidate(); return; }
                }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Малюємо клітинки
            for (int y = 0; y < MazeData.Cells; y++)
                for (int x = 0; x < MazeData.Cells; x++)
                    g.FillRectangle(new SolidBrush(UIStyle.GridColor), OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL), CELL, CELL);

            // Малюємо кути та стіни
            Brush b = new SolidBrush(UIStyle.AccentColor);
            for (int y = 0; y <= MazeData.Cells; y++)
                for (int x = 0; x <= MazeData.Cells; x++)
                {
                    bool wall = false;
                    if (x <= MazeData.Cells && y < MazeData.Cells && data.VerticalWalls[x, y]) wall = true;
                    if (x <= MazeData.Cells && y > 0 && data.VerticalWalls[x, y - 1]) wall = true;
                    if (x < MazeData.Cells && y <= MazeData.Cells && data.HorizontalWalls[x, y]) wall = true;
                    if (x > 0 && y <= MazeData.Cells && data.HorizontalWalls[x - 1, y]) wall = true;

                    if (wall) g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL) - WALL, WALL, WALL);

                    if (x <= MazeData.Cells && y < MazeData.Cells && data.VerticalWalls[x, y])
                        g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL), WALL, CELL);

                    if (x < MazeData.Cells && y <= MazeData.Cells && data.HorizontalWalls[x, y])
                        g.FillRectangle(b, OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL) - WALL, CELL, WALL);
                }
        }
    }
}