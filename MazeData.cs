using System;

namespace MazeGame
{
    public class MazeData
    {
        public const int Cells = 10;

        // Стіни
        public bool[,] VerticalWalls = new bool[Cells + 1, Cells];
        public bool[,] HorizontalWalls = new bool[Cells, Cells + 1];

        // Предмети
        public string[,] Items = new string[Cells, Cells];

        public MazeData()
        {
            // Ініціалізація зовнішніх стін чорними, внутрішніх білими
            for (int i = 0; i <= Cells; i++)
                for (int j = 0; j < Cells; j++)
                    VerticalWalls[i, j] = (i == 0 || i == Cells);

            for (int i = 0; i < Cells; i++)
                for (int j = 0; j <= Cells; j++)
                    HorizontalWalls[i, j] = (j == 0 || j == Cells);
        }

        public string ToJson() => System.Text.Json.JsonSerializer.Serialize(this);
        public static MazeData FromJson(string json) => System.Text.Json.JsonSerializer.Deserialize<MazeData>(json);
    }
}
