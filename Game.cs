using Raylib_cs;

namespace PacManGame
{
    enum LevelTransitionState
    {
        None,
        LevelEnding,
        LevelStarting,
    }

    /// <summary>
    /// The game itself, one frame at a time. Shared by every platform: Program.cs only opens it
    /// and decides when each frame runs.
    /// </summary>
    static class Game
    {
        static bool isFrozen; // to ensure all entities remain in place
        static bool ResetGame; // flag for reseting games
        static int PacManAnimFrameIndex = Constants.PacManFrames.ClosedMouth; // to switch pacmans sprite animation
        static int GhostAnimFrameIndex; // to switch ghosts sprite animation
        static bool playDeathAnim; // to play pacmans death animation
        static LevelTransitionState transitionState = LevelTransitionState.None;

        static Board board = null!; // these five are created by NewGame
        static Fruit fruit = null!;
        static PacMan pacman = null!;
        static List<Ghost> ghosts = null!;
        static Schedule schedule = null!;

        /// <summary>Best score so far, including the game in progress.</summary>
        public static int HighScore
        {
            get => board.HighScore;
            set => board.HighScore = value;
        }

        /// <summary>Loads the sounds and opens the window. Call once, before NewGame.</summary>
        public static void Initialize()
        {
            Audio.Initialize();

            int screenWidth = (int)(
                Levels.board[0].Length * Constants.Display.TileSize * Constants.Display.DrawScale
            );
            int screenHeight = (int)(
                Levels.board.Length * Constants.Display.TileSize * Constants.Display.DrawScale
            );
            Raylib.InitWindow(screenWidth, screenHeight, Constants.Display.WindowTitle);
        }

        /// <summary>Starts from level 1. Can be called again after a game over.</summary>
        public static void NewGame()
        {
            board = new(Levels.board, Constants.Display.TileSize, Constants.Display.TileSize);

            fruit = new Fruit(Constants.Tiles.FruitSpawn.X, Constants.Tiles.FruitSpawn.Y, board);
            pacman = new PacMan(
                Constants.Tiles.PacManStart.X,
                Constants.Tiles.PacManStart.Y,
                board,
                fruit
            );
            Ghost blinky = new Ghost(
                Constants.Tiles.BlinkyStart.X,
                Constants.Tiles.BlinkyStart.Y,
                board,
                Constants.Tiles.BlinkyScatter.X,
                Constants.Tiles.BlinkyScatter.Y,
                pacman,
                GhostType.Blinky
            );
            Ghost pinky = new Ghost(
                Constants.Tiles.PinkyStart.X,
                Constants.Tiles.PinkyStart.Y,
                board,
                Constants.Tiles.PinkyScatter.X,
                Constants.Tiles.PinkyScatter.Y,
                pacman,
                GhostType.Pinky
            );
            Ghost inky = new Ghost(
                Constants.Tiles.InkyStart.X,
                Constants.Tiles.InkyStart.Y,
                board,
                Constants.Tiles.InkyScatter.X,
                Constants.Tiles.InkyScatter.Y,
                pacman,
                GhostType.Inky
            );
            Ghost clyde = new Ghost(
                Constants.Tiles.ClydeStart.X,
                Constants.Tiles.ClydeStart.Y,
                board,
                Constants.Tiles.ClydeScatter.X,
                Constants.Tiles.ClydeScatter.Y,
                pacman,
                GhostType.Clyde
            );
            inky.SetBlinky(blinky);
            ghosts = [blinky, inky, clyde, pinky];
            schedule = new Schedule(ghosts, board.LEVEL);

            pacman.SetGhosts(ghosts);
            pacman.SetTimer(schedule);

            isFrozen = false;
            ResetGame = false;
            PacManAnimFrameIndex = Constants.PacManFrames.ClosedMouth;
            GhostAnimFrameIndex = 0;
            playDeathAnim = false;
            transitionState = LevelTransitionState.None;

            Timers.Initialize();
            Renderer.UnloadBoardTexture();
            Renderer.InitBoardTexture(board);
            Audio.Play(SfxType.Start);
        }

        // TODO: Work on this function, include breaking bits and also simplifying the timer/sound logic
        /// <summary>Runs and draws one frame.</summary>
        /// <returns>False once the game is over.</returns>
        public static bool UpdateFrame()
        {
            if (ResetGame)
            {
                ResetGame = false;
                GameReset(pacman);
            }
            bool anyGhostEaten = ghosts.Any(g => g.DeathState.Equals(DiedTransitionState.JustDied));
            if (anyGhostEaten)
            {
                Timers.Resume(TimerType.GhostEaten);
                if (Timers.IsDone(TimerType.GhostEaten))
                {
                    Timers.PauseAndReset(TimerType.GhostEaten);
                    foreach (var g in ghosts)
                        if (g.DeathState.Equals(DiedTransitionState.JustDied))
                            g.DeathState = DiedTransitionState.LateDied;
                    anyGhostEaten = false; // pause is over as of this frame
                }
            }
            isFrozen = ComputeIsFrozen(anyGhostEaten);

            MusicType currentMusic = DecideSiren(board, pacman, schedule);
            bool inLevelTransition = !transitionState.Equals(LevelTransitionState.None);
            if (inLevelTransition || (isFrozen && !currentMusic.Equals(MusicType.Fright)))
                Audio.StopSiren();
            else
                Audio.PlaySiren(currentMusic);
            Audio.UpdateSiren();
            // 2. Everyone uses that same, already-final isFrozen value.
            CanChangeAnimation();
            HandleInput(pacman);

            // Snapshot everyone's tile before anyone moves, so CheckGhostCollisions can catch
            // Pac-Man and a ghost swapping tiles head-on within this frame.
            pacman.RecordPreviousTile();
            foreach (var ghost in ghosts)
                ghost.RecordPreviousTile();

            pacman.UpdateLoop(isFrozen);

            if (board.isLevelFinished())
            {
                PacManAnimFrameIndex = Constants.PacManFrames.ClosedMouth;

                switch (transitionState)
                {
                    case LevelTransitionState.None:
                        transitionState = LevelTransitionState.LevelEnding;
                        Timers.ResumeAndReset(TimerType.LevelEnd);
                        break;

                    case LevelTransitionState.LevelEnding:
                        if (Timers.IsDone(TimerType.LevelEnd))
                        {
                            Timers.PauseAndReset(TimerType.LevelEnd);
                            Timers.ResumeAndReset(TimerType.LevelStart);
                            transitionState = LevelTransitionState.LevelStarting;
                        }
                        break;

                    case LevelTransitionState.LevelStarting:
                        if (Timers.IsDone(TimerType.LevelStart))
                        {
                            Timers.PauseAndReset(TimerType.LevelStart);
                            pacman.ResetForNextLevel();
                            Timers.ResumeAndReset(TimerType.GameStart);
                            transitionState = LevelTransitionState.None;
                        }
                        break;
                }
                isFrozen = ComputeIsFrozen(anyGhostEaten);
            }
            if (!pacman.IsValidMove(pacman.direction) && !playDeathAnim)
                PacManAnimFrameIndex = Constants.PacManFrames.AgainstWall;

            foreach (var ghost in ghosts)
                ghost.Move(isFrozen);

            if (!playDeathAnim)
                pacman.CheckGhostCollisions();

            if (pacman.HasDied)
            {
                Timers.Resume(TimerType.PacManDeath);
                // Audio.Play(SfxType.Death_0);
                if (Timers.IsDone(TimerType.PacManDeath))
                {
                    Audio.Play(SfxType.Death0);
                    Timers.PauseAndReset(TimerType.PacManDeath);
                    PacManAnimFrameIndex = 0;
                    playDeathAnim = true;
                    pacman.HasDied = false;
                }
            }
            if (pacman.LIVES == 0 && !playDeathAnim && !pacman.HasDied)
            {
                Timers.Pause(TimerType.GameStart);
                Timers.Resume(TimerType.GameOver);
                if (Timers.IsDone(TimerType.GameOver))
                {
                    // DO WHATEVER WE NEED TO DO WHEN THE GAME ENDS
                    board.UpdateHighScore();
                    Timers.PauseAndReset(TimerType.GameOver);
                    return false;
                }
            }

            schedule.UpdateTimer(isFrozen);
            Timers.Update();

            // Off-screen board updates must happen outside BeginDrawing/EndDrawing
            Renderer.UpdateBoardTexture(board);

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);

            Renderer.DrawBoard(board, !Timers.IsPaused(TimerType.LevelStart));
            Renderer.DrawFruit(fruit, board.LEVEL);
            if (
                !playDeathAnim
                && !Timers.IsRunning(TimerType.StartTimer)
                && Timers.IsPaused(TimerType.LevelStart)
                && Timers.IsPaused(TimerType.GameOver)
            )
                Renderer.DrawGhosts(ghosts, GhostAnimFrameIndex);
            if (!Timers.IsRunning(TimerType.StartTimer) && Timers.IsPaused(TimerType.GameOver))
                Renderer.DrawPacMan(pacman, PacManAnimFrameIndex, playDeathAnim);
            Renderer.DrawAllMessages(board, pacman);

            Raylib.EndMode2D();
            Raylib.EndDrawing();
            return true;
        }

        static bool ComputeIsFrozen(bool anyGhostEaten) =>
            Timers.IsRunning(TimerType.GameStart)
            || Timers.IsRunning(TimerType.StartTimer)
            || playDeathAnim
            || anyGhostEaten
            || pacman.HasDied
            || !Timers.IsPaused(TimerType.LevelStart)
            || !Timers.IsPaused(TimerType.GameOver)
            || !transitionState.Equals(LevelTransitionState.None)
            || !Timers.IsPaused(TimerType.LevelEnd);

        /// <summary>Asks Pac-Man to turn as soon as he can, for controls other than the keyboard.</summary>
        public static void Steer(Vector2D direction) => pacman.ChangeBufferDirection(direction);

        static void HandleInput(PacMan pacman)
        {
            if (Raylib.IsKeyDown(KeyboardKey.Up) || Raylib.IsKeyDown(KeyboardKey.W))
                pacman.ChangeBufferDirection(Vector2D.Up);
            else if (Raylib.IsKeyDown(KeyboardKey.Down) || Raylib.IsKeyDown(KeyboardKey.S))
                pacman.ChangeBufferDirection(Vector2D.Down);
            else if (Raylib.IsKeyDown(KeyboardKey.Left) || Raylib.IsKeyDown(KeyboardKey.A))
                pacman.ChangeBufferDirection(Vector2D.Left);
            else if (Raylib.IsKeyDown(KeyboardKey.Right) || Raylib.IsKeyDown(KeyboardKey.D))
                pacman.ChangeBufferDirection(Vector2D.Right);
        }

        static MusicType DecideSiren(Board board, PacMan pacMan, Schedule schedule)
        {
            if (pacMan.IsGhostRunningToHome())
                return MusicType.Eyes;
            else if (schedule.IsFrightMode())
                return MusicType.Fright;
            switch (board.RemainingDots)
            {
                case > Constants.Audio.Siren1StartsAt:
                    return MusicType.Siren0;
                case > Constants.Audio.Siren2StartsAt:
                    return MusicType.Siren1;
                case > Constants.Audio.Siren3StartsAt:
                    return MusicType.Siren2;
                case > Constants.Audio.Siren4StartsAt:
                    return MusicType.Siren3;
                case >= 0:
                    return MusicType.Siren4;
                default:
                    return MusicType.Siren0;
            }
        }

        public static void CanChangeAnimation()
        {
            if (isFrozen && !playDeathAnim)
            {
                Timers.Pause(TimerType.PacManAnim);
                Timers.Pause(TimerType.GhostAnim);
                return;
            }
            Timers.Resume(TimerType.PacManAnim);
            Timers.Resume(TimerType.GhostAnim);

            if (!playDeathAnim)
                IncrementPacManTimers(
                    Sprites.PacmanDirectionList[0].Count,
                    Constants.Timers.PacManAnimFrames
                );
            else
                IncrementPacManTimers(
                    Sprites.PacManDead.Count,
                    Constants.Timers.PacManDeathAnimFrames
                );

            IncrementGhostTimer(Sprites.BlinkyDirectionList[0].Count);

            if (Timers.IsDone(TimerType.PelletAnim))
                Timers.ResetTimer(TimerType.PelletAnim);
        }

        public static void GameReset(PacMan pacMan)
        {
            playDeathAnim = false;
            Audio.Play(SfxType.Death1);
            isFrozen = false;
            PacManAnimFrameIndex = Sprites.PacmanDirectionList[0].Count - 1;
            Timers.ResumeAndReset(TimerType.GameStart);
            pacMan.ResetGame();
        }

        public static void IncrementPacManTimers(int AvailableFrames, int FrameBuffer)
        {
            if (Timers.IsDone(TimerType.PacManAnim))
            {
                PacManAnimFrameIndex = (PacManAnimFrameIndex + 1) % AvailableFrames;
                if (PacManAnimFrameIndex + 1 == Sprites.PacManDead.Count)
                    ResetGame = true;
                Timers.ResetTimer(TimerType.PacManAnim, FrameBuffer);
            }
        }

        public static void IncrementGhostTimer(int AvailableFrames)
        {
            if (Timers.IsDone(TimerType.GhostAnim))
            {
                GhostAnimFrameIndex = (GhostAnimFrameIndex + 1) % AvailableFrames;
                Timers.ResetTimer(TimerType.GhostAnim);
            }
        }
    }
}
