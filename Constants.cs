namespace PacManGame
{
    public static class Constants
    {
        public static class Display
        {
            public const string WindowTitle = "Pac-Man";
            public const int TargetFps = 60;
            public const int TileSize = 8;
            public const float DrawScale = 2f;
        }

        public static class Paths
        {
            public const string Icon = "assets/icons/Pacman.png";
            public const string SpriteSheet = "assets/sprites/AllSprites.png";
            public const string TextSheet = "assets/sprites/text.png";
            public const string FullBoard = "assets/sprites/full_board.png";
            public const string EmptyBoard = "assets/sprites/empty_board.png";
            public const string WhiteBoard = "assets/sprites/white_board.png";
            public const string SoundsDirectory = "assets/sounds";
            public const string SoundExtension = ".wav";
            public const string SaveDirectory = "save";
            public const string HighScoreFile = SaveDirectory + "/highscore.txt";
        }

        public static class Scoring
        {
            public const int DotPoints = 10;
            public const int PowerPelletPoints = 50;
            public const int GhostBasePoints = 200;
            public const int ExtraLifeScore = 10000;
            public const int DefaultHighScore = 10000;
        }

        public static class Gameplay
        {
            public const int StartingLives = 3;
            public const int RngSeed = 12345;
            public const int MaxLevel = 21;
            public const int FinalScheduleLevel = 5;
            public const int DotFreezeFrames = 1;
            public const int PowerPelletFreezeFrames = 3;
        }

        public static class Movement
        {
            public const int SpeedUnitsPerPixel = 79;
            public const int DeadGhostSpeed = 250;
            public const int GhostHouseSpeed = 60;
        }

        public static class Tiles
        {
            public static readonly (int X, int Y) PacManStart = (13, 26);
            public static readonly (int X, int Y) FruitSpawn = (13, 26);

            /// <summary>Tile just outside the house door; also where dead ghosts head to.</summary>
            public static readonly (int X, int Y) GhostHouseDoor = (13, 14);

            /// <summary>Middle of the ghost house, directly below the door.</summary>
            public static readonly (int X, int Y) GhostHouseCenter = (13, 17);
            public static readonly (int X, int Y) BlinkyStart = (13, 14);
            public static readonly (int X, int Y) PinkyStart = (13, 17);
            public static readonly (int X, int Y) InkyStart = (11, 17);
            public static readonly (int X, int Y) ClydeStart = (15, 17);

            // Scatter targets can sit outside the maze; ghosts only steer toward them.
            public static readonly (int X, int Y) BlinkyScatter = (26, 0);
            public static readonly (int X, int Y) PinkyScatter = (3, 0);
            public static readonly (int X, int Y) InkyScatter = (28, 35);
            public static readonly (int X, int Y) ClydeScatter = (0, 35);
        }

        public static class GhostAI
        {
            /// <summary>How many tiles ahead of Pac-Man Pinky targets.</summary>
            public const int PinkyLookAheadTiles = 4;

            /// <summary>How many tiles ahead of Pac-Man Inky's pivot point is.</summary>
            public const int InkyLookAheadTiles = 2;

            /// <summary>Clyde chases while farther than this from Pac-Man, otherwise scatters.</summary>
            public const int ClydeShyDistance = 8;
        }

        public static class FruitBonus
        {
            /// <summary>Dots eaten in a level at which the first and second fruit appear.</summary>
            public const int FirstSpawnDotsEaten = 70;
            public const int SecondSpawnDotsEaten = 170;

            /// <summary>A fruit stays for MinVisibleSeconds plus a random 0..VisibleJitterSeconds.</summary>
            public const double MinVisibleSeconds = 9.0;
            public const double VisibleJitterSeconds = 1.0;

            /// <summary>How long the points sprite shows after a fruit is eaten.</summary>
            public const int PointsDisplayFrames = 120;
        }

        public static class Audio
        {
            public const int Siren1StartsAt = 104;
            public const int Siren2StartsAt = 76;
            public const int Siren3StartsAt = 34;
            public const int Siren4StartsAt = 10;
        }

        public static class Timers
        {
            /// <summary>"READY!" pause before play starts on the very first game.</summary>
            public const int FirstGameStartFrames = 240;

            /// <summary>"READY!" pause after a death or a new level.</summary>
            public const int GameStartFrames = 60;

            /// <summary>How long "PLAYER ONE" shows at the start.</summary>
            public const int PlayerOneFrames = 120;

            public const int PacManDeathFrames = 60;
            public const int GhostEatenFrames = 60;
            public const int LevelEndFrames = 120;
            public const int LevelStartFrames = 260;
            public const int GameOverFrames = 300;

            // Animation: frames each sprite frame is held for.
            public const int PacManAnimFrames = 3;
            public const int PacManDeathAnimFrames = 10;
            public const int GhostAnimFrames = 3;
            public const int PelletAnimFrames = 60;

            // Blinking: frames per on/off half-cycle.
            public const int PelletFlashFrames = 15;
            public const int LevelFlashFrames = 15;
            public const int FrightFlashFrames = 14;
        }

        /// <summary>Indexes into Pac-Man's sprite frames.</summary>
        public static class PacManFrames
        {
            public const int ClosedMouth = 2;
            public const int AgainstWall = 1;
        }

        public static class Hud
        {
            public const int ScoreRow = 1;
            public const int ScoreCol = 2;
            public const int HighScoreCol = 10;

            /// <summary>Tile row of the lives / fruit strip under the maze.</summary>
            public const int BottomRow = 34;
            public const int LivesStartCol = 3;
            public const int FruitEndCol = 25;

            /// <summary>Columns between icons (icons are two tiles wide).</summary>
            public const int IconSpacing = 2;

            /// <summary>Most recent levels whose fruit is shown in the bottom strip.</summary>
            public const int MaxFruitIcons = 7;
        }
    }
}
