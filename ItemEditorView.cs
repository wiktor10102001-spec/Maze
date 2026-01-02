using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MazeGame
{
    public class GameItem
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
    }

    public class ItemEditorView : UserControl
    {
        MainForm main;
        MazeData data;
        const int CELL = 30, WALL = 6, OFFSET = 70;

        List<GameItem> inventory = new List<GameItem>();
        GameItem selectedItem = null;
        FlowLayoutPanel pnlInventory;
        ToolTip toolTip = new ToolTip();

        public ItemEditorView(MainForm m, MazeData d)
        {
            main = m; data = d;
            DoubleBuffered = true;
            BackColor = UIStyle.BackColor;

            InitInventory();

            pnlInventory = new FlowLayoutPanel
            {
                Left = 520,
                Top = OFFSET,
                Width = 280,
                Height = 350,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            Controls.Add(pnlInventory);

            Button btnPlay = new Button { Text = "ПОЧАТИ БІЙ ⚔", Left = 550, Top = 430, Width = 200, Height = 45 };
            UIStyle.ApplyButtonStyle(btnPlay);
            btnPlay.Click += (s, e) => {
                // 1. Перевірка чи всі предмети на полі
                if (inventory.Count > 0)
                {
                    MessageBox.Show($"Розставте всі предмети! Залишилось: {inventory.Count}");
                    return;
                }

                // 2. Перевірка чи всі вони доступні (ваш новий метод)
                if (!CheckItemsConnectivity())
                {
                    MessageBox.Show("Помилка прохідності! Деякі предмети заблоковані іншими предметами або стінами. " +
                                    "Пам'ятайте: проходити можна лише крізь порожні клітинки та двері.");
                    return;
                }

                // Якщо все ок - запускаємо гру
                main.ShowView(new GameView(main, data));
            };

            Button btnBack = new Button { Text = "← РЕД. СТІН", Left = 550, Top = 485, Width = 200, Height = 45 };
            UIStyle.ApplyButtonStyle(btnBack);
            btnBack.BackColor = Color.FromArgb(70, 40, 40);
            btnBack.Click += (s, e) => main.ShowView(new MapEditorView(main, data));

            Controls.Add(btnPlay);
            Controls.Add(btnBack);

            RefreshInventoryUI();
            this.MouseClick += ItemEditorView_MouseClick;
        }

        private void InitInventory()
        {
            inventory.Clear();

            // 1. Створюємо "майстер-список" усіх предметів, які мають бути в грі взагалі
            List<GameItem> masterList = new List<GameItem>();

            // Бомби
            for (int i = 0; i < 2; i++) masterList.Add(new GameItem { ID = "B", Name = "Бомба", Icon = "💣", Description = "Вибухає при контакті" });
            // Аптечка
            masterList.Add(new GameItem { ID = "H", Name = "Аптечка", Icon = "💊", Description = "Відновлює здоров'я" });
            // Скрині
            masterList.Add(new GameItem { ID = "TR", Name = "Справжня скриня", Icon = "💰", Description = "Ціль гри: знайти її!" });
            for (int i = 0; i < 3; i++) masterList.Add(new GameItem { ID = "TF", Name = "Фейкова скриня", Icon = "📦", Description = "Пастка! Схожа на справжню" });
            // Двері
            string[] doorIcons = { "🚪1", "🚪2", "🚪3", "🚪I", "🚪II", "🚪III" };
            foreach (var icon in doorIcons)
            {
                masterList.Add(new GameItem { ID = "D" + icon.Substring(1), Name = "Двері", Icon = icon, Description = "Портал" });
            }

            // 2. Перевіряємо карту (data.Items) і видаляємо з майстер-списку те, що вже стоїть на полі
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    string iconOnMap = data.Items[x, y];
                    if (iconOnMap != null)
                    {
                        // Шукаємо цей предмет у нашому списку і видаляємо одну одиницю
                        var itemOnMap = masterList.FirstOrDefault(i => i.Icon == iconOnMap);
                        if (itemOnMap != null)
                        {
                            masterList.Remove(itemOnMap);
                        }
                    }
                }
            }

            // 3. Те, що залишилося в masterList — це і є наш актуальний інвентар
            inventory.AddRange(masterList);
        }

        private void RefreshInventoryUI()
        {
            pnlInventory.Controls.Clear();
            var grouped = inventory.GroupBy(x => x.ID);
            foreach (var group in grouped)
            {
                var item = group.First();
                Button b = new Button
                {
                    Text = $"{item.Icon}\nx{group.Count()}",
                    Width = 80,
                    Height = 80,
                    Font = new Font("Segoe UI Emoji", 12, FontStyle.Bold),
                    Tag = item
                };
                UIStyle.ApplyButtonStyle(b);
                if (selectedItem != null && selectedItem.ID == item.ID) b.BackColor = UIStyle.AccentColor;
                toolTip.SetToolTip(b, $"{item.Name}\n{item.Description}");
                b.Click += (s, e) => { selectedItem = item; RefreshInventoryUI(); };
                pnlInventory.Controls.Add(b);
            }
        }

        private void ItemEditorView_MouseClick(object sender, MouseEventArgs e)
        {
            int x = (e.X - OFFSET) / (CELL + WALL);
            int y = (e.Y - OFFSET) / (CELL + WALL);
            if (x < 0 || x >= 10 || y < 0 || y >= 10) return;

            if (data.Items[x, y] != null)
            {
                var recovered = FindItemByIcon(data.Items[x, y]);
                if (recovered != null) inventory.Add(recovered);
                data.Items[x, y] = null;
            }
            else if (selectedItem != null)
            {
                data.Items[x, y] = selectedItem.Icon;
                inventory.Remove(selectedItem);
                selectedItem = inventory.FirstOrDefault(i => i.ID == selectedItem.ID);
            }
            RefreshInventoryUI();
            Invalidate();
        }

        private GameItem FindItemByIcon(string icon)
        {
            if (icon == "💣") return new GameItem { ID = "B", Name = "Бомба", Icon = "💣" };
            if (icon == "💊") return new GameItem { ID = "H", Name = "Аптечка", Icon = "💊" };
            if (icon == "💰") return new GameItem { ID = "TR", Name = "Справжня скриня", Icon = "💰" };
            if (icon == "📦") return new GameItem { ID = "TF", Name = "Фейкова скриня", Icon = "📦" };
            if (icon.StartsWith("🚪")) return new GameItem { ID = "D" + icon.Substring(1), Name = "Двері", Icon = icon };
            return null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Font emojiFont = new Font("Segoe UI Emoji", 12))
            {
                for (int y = 0; y < 10; y++)
                    for (int x = 0; x < 10; x++)
                    {
                        int px = OFFSET + x * (CELL + WALL), py = OFFSET + y * (CELL + WALL);
                        g.FillRectangle(new SolidBrush(UIStyle.GridColor), px, py, CELL, CELL);

                        if (data.Items[x, y] != null)
                            g.DrawString(data.Items[x, y], emojiFont, Brushes.White, px - 1, py + 3);
                    }
            }

            Brush b = new SolidBrush(UIStyle.AccentColor);
            for (int y = 0; y <= 10; y++)
                for (int x = 0; x <= 10; x++)
                {
                    if (x <= 10 && y < 10 && data.VerticalWalls[x, y]) g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL), WALL, CELL);
                    if (x < 10 && y <= 10 && data.HorizontalWalls[x, y]) g.FillRectangle(b, OFFSET + x * (CELL + WALL), OFFSET + y * (CELL + WALL) - WALL, CELL, WALL);
                    bool c = (x <= 10 && y < 10 && data.VerticalWalls[x, y]) || (x <= 10 && y > 0 && data.VerticalWalls[x, y - 1]) || (x < 10 && y <= 10 && data.HorizontalWalls[x, y]) || (x > 0 && y <= 10 && data.HorizontalWalls[x - 1, y]);
                    if (c) g.FillRectangle(b, OFFSET + x * (CELL + WALL) - WALL, OFFSET + y * (CELL + WALL) - WALL, WALL, WALL);
                }
        }

        private bool CheckItemsConnectivity()
        {
            // 1. Збираємо всі координати, де стоять предмети
            List<Point> itemPoints = new List<Point>();
            for (int y = 0; y < 10; y++)
                for (int x = 0; x < 10; x++)
                    if (data.Items[x, y] != null) itemPoints.Add(new Point(x, y));

            if (itemPoints.Count == 0) return true;

            // 2. Налаштування BFS
            HashSet<Point> reachedItems = new HashSet<Point>();
            Queue<Point> queue = new Queue<Point>();
            bool[,] visited = new bool[10, 10];

            // Починаємо пошук з першого знайденого предмета
            Point start = itemPoints[0];
            queue.Enqueue(start);
            visited[start.X, start.Y] = true;
            reachedItems.Add(start);

            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();

                // 4 напрямки руху
                Point[] directions = { new Point(0, -1), new Point(1, 0), new Point(0, 1), new Point(-1, 0) };

                foreach (var dir in directions)
                {
                    int nx = current.X + dir.X;
                    int ny = current.Y + dir.Y;

                    // Перевірка меж масиву
                    if (nx < 0 || nx >= 10 || ny < 0 || ny >= 10) continue;

                    // Якщо вже були тут — пропускаємо
                    if (visited[nx, ny]) continue;

                    // Перевірка стін (чи можна пройти в сусідню клітинку)
                    if (dir.Y == -1 && data.HorizontalWalls[current.X, current.Y]) continue; // Стіна зверху
                    if (dir.X == 1 && data.VerticalWalls[current.X + 1, current.Y]) continue; // Стіна справа
                    if (dir.Y == 1 && data.HorizontalWalls[current.X, current.Y + 1]) continue; // Стіна знизу
                    if (dir.X == -1 && data.VerticalWalls[current.X, current.Y]) continue; // Стіна зліва

                    // Якщо ми тут — шлях фізично вільний від стін лабіринту
                    visited[nx, ny] = true;
                    string itemAtTarget = data.Items[nx, ny];

                    if (itemAtTarget != null)
                    {
                        // Ми знайшли якийсь предмет
                        reachedItems.Add(new Point(nx, ny));

                        // УМОВА: Якщо це двері, ми можемо пройти КРІЗЬ них (додаємо в чергу)
                        // Якщо це бомба, скриня або аптечка — ми їх знайшли, але пройти крізь них не можемо
                        if (itemAtTarget.StartsWith("🚪"))
                        {
                            queue.Enqueue(new Point(nx, ny));
                        }
                    }
                    else
                    {
                        // Клітинка порожня — додаємо в чергу для подальшого пошуку
                        queue.Enqueue(new Point(nx, ny));
                    }
                }
            }

            // 3. Результат: чи до всіх предметів вдалося дістатися
            return reachedItems.Count == itemPoints.Count;
        }
    }
}