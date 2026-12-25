using System.Numerics;
using System.Runtime.InteropServices;
using Raylib_cs;
using static PacManGame.Constants.Display;

namespace PacManGame
{
    public static class Renderer
    {
        const float ArtOffsetX = 1f;
        const int BoardSheetRowOffset = 3; // the board PNGs start at grid row 3 (rows 0-2 are the score area)
        static RenderTexture2D boardTex;
        static bool boardTexLoaded;
        static Texture2D spriteSheet = Raylib.LoadTexture(Constants.Paths.SpriteSheet);
        static Texture2D emptyBoardSheet = Raylib.LoadTexture(Constants.Paths.EmptyBoard);
        static Texture2D fullBoardSheet = Raylib.LoadTexture(Constants.Paths.FullBoard);
        static Texture2D textSheet = Raylib.LoadTexture(Constants.Paths.TextSheet);
        static Texture2D whiteSheet = Raylib.LoadTexture(Constants.Paths.WhiteBoard);

        public static void DrawSpriteCentered(
            Rectangle src,
            float gameX,
            float gameY,
            float rotation = 0f
        )
        {
            Rectangle dest = new Rectangle(
                gameX * DrawScale,
                gameY * DrawScale,
                src.Width * DrawScale,
                src.Height * DrawScale
            );
            Vector2 origin = new Vector2(dest.Width / 2, dest.Height / 2);
            Raylib.DrawTexturePro(spriteSheet, src, dest, origin, rotation, Color.White);
        }

        public static void DrawSpriteAtTile(Rectangle src, int col, int row)
        {
            Rectangle dest = new Rectangle(
                col * TileSize * DrawScale,
                row * TileSize * DrawScale,
                src.Width * DrawScale,
                src.Height * DrawScale
            );
            Raylib.DrawTexturePro(spriteSheet, src, dest, Vector2.Zero, 0f, Color.White);
        }

        public static void InitBoardTexture(Board board)
        {
            boardTex = Raylib.LoadRenderTexture(
                board.Grid.GetLength(1) * TileSize,
                board.Grid.GetLength(0) * TileSize
            );
            boardTexLoaded = true;
            board.NeedsFullRedraw = true;
        }

        public static void UnloadBoardTexture()
        {
            if (boardTexLoaded)
                Raylib.UnloadRenderTexture(boardTex);
            boardTexLoaded = false;
        }

        // Call every frame BEFORE Raylib.BeginDrawing. Re-bakes the whole board when needed
        // (start / new level), otherwise only erases tiles that were eaten since last frame.
        public static void UpdateBoardTexture(Board board)
        {
            if (!board.NeedsFullRedraw && board.ClearedTiles.Count == 0)
                return;

            Raylib.BeginTextureMode(boardTex);
            if (board.NeedsFullRedraw)
            {
                Raylib.ClearBackground(Color.Black);
                Raylib.DrawTexture(fullBoardSheet, 0, BoardSheetRowOffset * TileSize, Color.White);
                board.NeedsFullRedraw = false;
            }
            foreach (var (row, col) in board.ClearedTiles)
            {
                Rectangle src = BoardSheetSrc(col, row);
                Raylib.DrawTextureRec(
                    emptyBoardSheet,
                    src,
                    new Vector2(col * TileSize, row * TileSize),
                    Color.White
                );
            }
            board.ClearedTiles.Clear();
            Raylib.EndTextureMode();
        }

        // Draws the baked board (one draw call) plus the blinking power pellets on top.
        // During the level-start flash the plain white/blue boards are drawn instead.
        public static void DrawBoard(Board board, bool levelStartActive)
        {
            if (levelStartActive)
            {
                // Divide first, then take % 2: the colour holds for LevelFlashFrames before switching
                bool isWhite =
                    Timers.GetValue(TimerType.LevelStart) / Constants.Timers.LevelFlashFrames % 2
                    == 0;
                Texture2D sheet = isWhite ? whiteSheet : emptyBoardSheet;

                Vector2 pos = new Vector2(0, BoardSheetRowOffset * TileSize * DrawScale);
                Raylib.DrawTextureEx(sheet, pos, 0f, DrawScale, Color.White);
                return;
            }

            Texture2D t = boardTex.Texture;
            Rectangle src = new Rectangle(0, 0, t.Width, -t.Height); // render textures are stored upside down
            Rectangle dest = new Rectangle(0, 0, t.Width * DrawScale, t.Height * DrawScale);
            Raylib.DrawTexturePro(t, src, dest, Vector2.Zero, 0f, Color.White);

            DrawPowerPellets(board);
        }

        static void DrawPowerPellets(Board board)
        {
            bool isPelletVisible =
                Timers.GetValue(TimerType.PelletAnim) / Constants.Timers.PelletFlashFrames % 2 == 0;
            foreach (var (row, col) in board.PowerPelletsCords)
            {
                if (!board.Grid[row, col].HasPowerPellet())
                    continue; // already erased from the baked board
                Texture2D sheet = isPelletVisible ? fullBoardSheet : emptyBoardSheet;
                Rectangle dest = new Rectangle(
                    col * TileSize * DrawScale,
                    row * TileSize * DrawScale,
                    TileSize * DrawScale,
                    TileSize * DrawScale
                );
                Raylib.DrawTexturePro(
                    sheet,
                    BoardSheetSrc(col, row),
                    dest,
                    Vector2.Zero,
                    0f,
                    Color.White
                );
            }
        }

        static Rectangle BoardSheetSrc(int col, int row)
        {
            return new Rectangle(
                col * TileSize,
                (row - BoardSheetRowOffset) * TileSize,
                TileSize,
                TileSize
            );
        }

        public static void DrawPacMan(PacMan pacman, int PacManAnimFrameIndex, bool playDeathAnim)
        {
            Rectangle src;
            float rotation = 0f;
            if (pacman.IsGhostDead())
                src = new Rectangle(0, 0, 0, 0);
            else if (!playDeathAnim)
                src = Sprites.PacManDirectionSelector(pacman.direction)[PacManAnimFrameIndex];
            else
                src = Sprites.PacManDeathSelector()[PacManAnimFrameIndex];

            DrawSpriteCentered(src, pacman.PixelPosX, pacman.PixelPosY, rotation);
        }

        public static void DrawGhosts(List<Ghost> ghosts, int GhostAnimFrameIndex)
        {
            foreach (var ghost in ghosts)
            {
                Rectangle src;
                if (ghost.DeathState.Equals(DiedTransitionState.JustDied))
                    src = Sprites.GhostPointsSelector(ghost.PacMan.EatenGhostsCounter);
                else if (ghost.CurrentMode.Equals(ModeType.Dead))
                    src = Sprites.GhostDeadSelector(ghost.direction);
                else if (ghost.CurrentMode.Equals(ModeType.Fright))
                    src = Sprites.GhostFrightSelector(ghost.PacMan.schedule.isBlue)[
                        GhostAnimFrameIndex
                    ];
                else
                    src = Sprites.GhostTypeAndDirectionSelector(ghost.ghostType, ghost.direction)[
                        GhostAnimFrameIndex
                    ];
                // Ghost art is 14px wide inside a 16px cell with the blank columns on the LEFT
                // (cols 2-15), so its visual centre sits 1px right of the cell centre. Shift left
                // by 1 game pixel so ghosts are centred in corridors and symmetric in the house.
                DrawSpriteCentered(src, ghost.PixelPosX - ArtOffsetX, ghost.PixelPosY);
            }
        }

        public static void DrawFruit(Fruit fruit, int level)
        {
            if (!fruit.IsActive && fruit.PointsTimer == 0)
                return;
            Rectangle src;
            if (fruit.PointsTimer == 0)
                src = Sprites.FruitSelector(Levels.GetFruitEntry(level));
            else
                src = Sprites.FruitPointsSelector(Levels.GetFruitEntry(level));
            // Points sprites have different margins, so only the fruit art gets the shift
            float offsetX = fruit.PointsTimer == 0 ? ArtOffsetX : 0f;
            DrawSpriteCentered(src, fruit.PixelPosX - offsetX, fruit.PixelPosY);
        }

        // Drawing HUD elements here
        public static void DrawBottom(int LIVES, int Level)
        {
            for (int i = 0; i < LIVES; i++)
            {
                DrawPacManLife(
                    Constants.Hud.LivesStartCol + (i * Constants.Hud.IconSpacing),
                    Constants.Hud.BottomRow
                );
            }
            Level = Math.Min(Level, Constants.Gameplay.MaxLevel);

            // Show only the most recent levels' fruit, never going below level 1
            int startLevel = Math.Max(1, Level - Constants.Hud.MaxFruitIcons + 1);

            int j = 0;
            for (int lvl = startLevel; lvl <= Level; lvl++)
            {
                DrawBottomFruit(
                    lvl,
                    Constants.Hud.FruitEndCol - (j * Constants.Hud.IconSpacing),
                    Constants.Hud.BottomRow
                );
                j++;
            }
        }

        static void DrawBottomFruit(int Level, int col, int row)
        {
            DrawSpriteAtTile(Sprites.FruitSelector(Levels.GetFruitEntry(Level)), col, row);
        }

        static void DrawPacManLife(int col, int row)
        {
            DrawSpriteAtTile(Sprites.GetPacManLife(), col, row);
        }

        // Drawing Messages here
        public static void DrawAllMessages(Board board1, PacMan pacman)
        {
            if (!Timers.IsPaused(TimerType.StartTimer))
                DrawMessage(Messages.PlayerOne, TextColor.Cyan);
            if (!Timers.IsPaused(TimerType.GameStart))
                DrawMessage(Messages.Ready, TextColor.Yellow);
            if (!Timers.IsPaused(TimerType.GameOver))
                DrawMessage(Messages.GameOver, TextColor.Red);
            DrawMessage(Messages.HighScore, TextColor.White);
            DrawMessage(Messages.OneUp, TextColor.White);
            DrawMessage(Messages.MyMessage, TextColor.Pink);
            DrawMessage(Messages.MyName, TextColor.White);
            DrawMessage(
                Messages.GetScore(board1.Score, Constants.Hud.ScoreCol, Constants.Hud.ScoreRow),
                TextColor.White
            );
            DrawMessage(
                Messages.GetScore(
                    board1.HighScore,
                    Constants.Hud.HighScoreCol,
                    Constants.Hud.ScoreRow
                ),
                TextColor.White
            );
            DrawBottom(pacman.LIVES - 1, board1.LEVEL);
        }

        static void DrawMessage(Dictionary<(int col, int row), char> message, TextColor color)
        {
            foreach (var kvp in message)
            {
                int col = kvp.Key.col;
                int row = kvp.Key.row;
                char c = kvp.Value;

                // Calculate screen position
                float x = col * TileSize * DrawScale;
                float y = row * TileSize * DrawScale;
                float size = TileSize * DrawScale;

                // Get the source rectangle from Glyphs
                Rectangle src = Glyphs.GetChar(color, c);
                Rectangle dest = new Rectangle(x, y, size, size);
                Vector2 origin = Vector2.Zero;

                Raylib.DrawTexturePro(textSheet, src, dest, origin, 0f, Color.White);
            }
        }
    }
}
