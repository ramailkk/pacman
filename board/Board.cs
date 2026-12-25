using System.Globalization;

namespace PacManGame
{
    public class Board
    {
        private static readonly Dictionary<int, (TileType Type, bool IsRedZone)> IntToTile = new()
        {
            { 0, (TileType.Empty, false) },
            { 1, (TileType.Wall, false) },
            { 2, (TileType.Dot, false) },
            { 3, (TileType.PowerPellet, false) },
            { 4, (TileType.Fruit, false) },
            { 5, (TileType.GhostHouse, false) },
            { 6, (TileType.DeadSpace, false) },
            { 7, (TileType.Tunnel, false) },
            { 8, (TileType.Empty, true) },
            { 9, (TileType.HouseGate, false) },
            { 10, (TileType.Dot, true) },
        };

        public int TileHeight { get; }
        public int TileWidth { get; }
        public int Score { get; set; }
        public int HighScore { get; set; }
        public int TotalDots { get; private set; }
        public int TotalPowerPellets { get; private set; }
        public int TotalSmallDots { get; private set; }
        public List<(int x, int y)> PowerPelletsCords;
        public int RemainingDots { get; private set; }
        public Tile[,] Grid { get; private set; }
        public int[][] Reference;
        public int LEVEL;
        public Random rng;
        public List<(int row, int col)> ClearedTiles = new();
        public bool NeedsFullRedraw = true;

        public Board(int[][] reference, int tileWidth, int tileHeight)
        {
            TileHeight = tileHeight;
            TileWidth = tileWidth;
            Reference = reference;
            Score = 0;
            HighScore = InitializeHighScore();
            TotalSmallDots = 0;
            TotalPowerPellets = 0;
            TotalDots = 0;
            RemainingDots = 0;
            rng = new Random(Constants.Gameplay.RngSeed);
            PowerPelletsCords = new List<(int x, int y)>(4);
            Grid = SetupBoard(reference);
            LEVEL = 1;
        }

        private Tile[,] SetupBoard(int[][] reference)
        {
            Tile[,] tiles = new Tile[reference.Length, reference[0].Length];
            for (int i = 0; i < tiles.GetLength(0); i++)
            {
                for (int j = 0; j < tiles.GetLength(1); j++)
                {
                    int value = reference[i][j];
                    (TileType type, bool isRedZone) = IntToTile[value];
                    tiles[i, j] = new Tile(TileHeight, TileWidth, type, isRedZone);
                    if (type == TileType.Dot)
                        TotalSmallDots++;
                    else if (type == TileType.PowerPellet)
                    {
                        PowerPelletsCords.Add((i, j));
                        TotalPowerPellets++;
                    }
                }
            }
            rng = new Random(Constants.Gameplay.RngSeed);
            TotalDots = TotalSmallDots + TotalPowerPellets;

            RemainingDots = TotalDots;
            return tiles;
        }

        public void UpdateScore(int points)
        {
            Score += points;
            if (Score > HighScore)
                HighScore = Score;
        }

        public void UpdateDotScore()
        {
            UpdateScore(Constants.Scoring.DotPoints);
            RemainingDots--;
        }

        public void UpdatePowerScore()
        {
            UpdateScore(Constants.Scoring.PowerPelletPoints);
            RemainingDots--;
        }

        public void UpdateFruitScore()
        {
            Score += Levels.GetEntry(LEVEL, Levels.BonusPoints);
        }

        public void SetupNextLevel()
        {
            TotalDots = 0;
            TotalPowerPellets = 0;
            TotalSmallDots = 0;
            RemainingDots = 0;
            Grid = SetupBoard(Reference);
            ClearedTiles.Clear();
            NeedsFullRedraw = true;
            LEVEL++;
        }

        public static int InitializeHighScore()
        {
            if (!File.Exists(Constants.Paths.HighScoreFile))
                return Constants.Scoring.DefaultHighScore;
            string highscore = File.ReadAllText(Constants.Paths.HighScoreFile);
            if (int.TryParse(highscore, CultureInfo.InvariantCulture, out int result))
                return result;
            return Constants.Scoring.DefaultHighScore;
        }

        public void UpdateHighScore()
        {
            Directory.CreateDirectory(Constants.Paths.SaveDirectory);
            File.WriteAllText(
                Constants.Paths.HighScoreFile,
                HighScore.ToString(CultureInfo.InvariantCulture)
            );
        }

        public void ClearTile(int tileX, int tileY)
        {
            Grid[tileY, tileX].RemoveDotOrPellet();
            ClearedTiles.Add((tileY, tileX));
        }

        public bool isLevelFinished()
        {
            return RemainingDots == 0;
        }
    }
}
