namespace PacManGame
{
    public sealed class PacMan : Actor
    {
        public int LIVES;
        public int MULT;
        public int EatenGhostsCounter;
        public Vector2D bufferDirection;
        public List<Ghost> ghosts = null!; // set by SetGhosts
        public Schedule schedule = null!; // set by SetTimer
        public Fruit Fruit;
        public int EatenDotCounter;
        public int FreezeFramesRemaining;
        public bool HasDied;
        public bool HasExtraLife;
        public bool isCornerTurn;
        private bool centering;
        private float cornerCenterX;
        private float cornerCenterY;

        public PacMan(int x, int y, Board board, Fruit fruit)
            : base(x, y, board)
        {
            Fruit = fruit;
            Initialize();
            HasExtraLife = false;
            LIVES = Constants.Gameplay.StartingLives;
        }

        public override void Initialize()
        {
            Fruit.SetInActive(false);
            base.Initialize();
            MULT = 0;
            bufferDirection = Vector2D.Zero;
            direction = Vector2D.Left;
            FreezeFramesRemaining = 0;
            centering = false;
        }

        public void UpdateLoop(bool Frozen)
        {
            Fruit.Update();
            CheckSpeed();
            Move(Frozen);
        }

        public void Move(bool Frozen)
        {
            if (Frozen)
                return;
            int moveCount = GetStepsThisTick();
            for (int i = 0; i < moveCount; i++)
            {
                if (FreezeFramesRemaining > 0)
                {
                    FreezeFramesRemaining--;
                    return;
                }
                DecideDirection();
                float newPixelX = PixelPosX + direction.X;
                float newPixelY = PixelPosY + direction.Y;
                (newPixelX, newPixelY) = CheckForTunnel(newPixelX, newPixelY);

                if (IsValidMove(direction))
                {
                    PixelPosX = newPixelX;
                    PixelPosY = newPixelY;
                    // important logic for aesthetic purposes
                    if (centering)
                    {
                        if (direction.X == 0)
                        {
                            PixelPosX += Math.Sign(cornerCenterX - PixelPosX);
                            if (PixelPosX == cornerCenterX)
                                centering = false;
                        }
                        else
                        {
                            PixelPosY += Math.Sign(cornerCenterY - PixelPosY);
                            if (PixelPosY == cornerCenterY)
                                centering = false;
                        }
                    }
                }
                CheckConsumables();
            }
        }

        public void CheckFreezeFrames()
        {
            if (FreezeFramesRemaining > 0)
                FreezeFramesRemaining--;
        }

        public void DecideDirection()
        {
            if (bufferDirection.Equals(Vector2D.Zero))
                return;
            if (IsValidMove(bufferDirection))
            {
                isCornerTurn =
                    !bufferDirection.Equals(direction)
                    && !bufferDirection.Equals(direction.Reverse());
                if (isCornerTurn)
                {
                    centering = true;
                    (int curTileX, int curTileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
                    (cornerCenterX, cornerCenterY) = ConvertTileToPixel(curTileX, curTileY);
                }
                ChangeDirection(bufferDirection);
                ChangeBufferDirection(Vector2D.Zero);
            }
        }

        public void ChangeBufferDirection(Vector2D bufferDirection)
        {
            this.bufferDirection = bufferDirection;
        }

        protected override bool IsTileWalkable(Tile tile)
        {
            return tile.IsWalkableForPacMan();
        }

        public (int TileX, int TileY) GetPacManTile()
        {
            return ConvertPixelToTile(PixelPosX, PixelPosY);
        }

        public void SetGhosts(List<Ghost> ghosts)
        {
            this.ghosts = ghosts;
        }

        public void SetTimer(Schedule schedule)
        {
            this.schedule = schedule;
        }

        public void CheckGhostCollisions()
        {
            foreach (var ghost in ghosts)
            {
                if (IsCollisionWithActor(ghost))
                {
                    if (ghost.CurrentMode.Equals(ModeType.Fright))
                    {
                        Audio.Play(SfxType.EatGhost);
                        ghost.DeathState = DiedTransitionState.JustDied;
                        ghost.UpdateMode(ModeType.Dead);
                        ghost.UpdateGhostHouseState(GhostHouseState.Enter);
                        ghost.justDied = true;
                        board.Score += Constants.Scoring.GhostBasePoints * (int)Math.Pow(2, MULT);
                        MULT++;
                        EatenGhostsCounter++;

                        // moving ghost to the end of the list so it gets rendered at the end
                        ghosts.Remove(ghost);
                        ghosts.Add(ghost);
                    }
                    else if (
                        !ghost.CurrentMode.Equals(ModeType.Fright)
                        && !ghost.CurrentMode.Equals(ModeType.Dead)
                        && !HasDied
                    )
                    {
                        LIVES--;
                        HasDied = true;
                    }
                    return;
                }
            }
        }

        public void ResetGame()
        {
            Initialize();
            foreach (var ghost in ghosts)
            {
                ghost.Initialize();
            }
            schedule.Initialize();
        }

        public void ResetForNextLevel()
        {
            EatenDotCounter = 0;
            Fruit.ResetForNextLevel();
            board.SetupNextLevel();
            schedule.CurrentLevel++;
            ResetGame();
        }

        public void CheckSpeed()
        {
            int Level = board.LEVEL;
            if (schedule.IsFrightMode())
                speed = Levels.GetEntry(Level, Levels.FrightPacManSpeed);
            else
                speed = Levels.GetEntry(Level, Levels.PacManSpeed);
        }

        public void CheckConsumables()
        {
            (int tileX, int tileY) = ConvertPixelToTile(this.PixelPosX, this.PixelPosY);
            Tile tile = board.Grid[tileY, tileX];

            if (tile.HasPowerPellet())
            {
                board.ClearTile(tileX, tileY);
                FreezeFramesRemaining = Constants.Gameplay.PowerPelletFreezeFrames;
                EatenDotCounter++;
                EatenGhostsCounter = 0;
                MULT = 0;
                schedule.InitiateFrightTimer();
                foreach (var ghost in ghosts)
                {
                    if (!ghost.CurrentMode.Equals(ModeType.Dead))
                        ghost.UpdateMode(ModeType.Fright);
                }
                board.UpdatePowerScore();
            }
            else if (tile.HasDot())
            {
                board.ClearTile(tileX, tileY);
                FreezeFramesRemaining = Constants.Gameplay.DotFreezeFrames;
                EatenDotCounter++;
                board.UpdateDotScore();
                Audio.PlayWaka();
            }
            else if (Fruit.IsActive)
            {
                if (PixelPosX == Fruit.PixelPosX && PixelPosY == Fruit.PixelPosY)
                {
                    Audio.Play(SfxType.EatFruit);
                    Fruit.SetInActive(true);
                    board.UpdateFruitScore();
                }
            }
            if (board.Score >= Constants.Scoring.ExtraLifeScore && !HasExtraLife)
            {
                Audio.Play(SfxType.ExtraLife);
                LIVES++;
                HasExtraLife = true;
            }
        }

        public bool IsGhostDead()
        {
            foreach (var ghost in ghosts)
            {
                if (ghost.DeathState.Equals(DiedTransitionState.JustDied))
                    return true;
            }
            return false;
        }

        public bool IsGhostRunningToHome()
        {
            foreach (var ghost in ghosts)
            {
                if (ghost.DeathState.Equals(DiedTransitionState.LateDied))
                    return true;
            }
            return false;
        }

        public bool IsGameOver()
        {
            return LIVES == 0;
        }
    }
}
