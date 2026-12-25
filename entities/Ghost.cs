using System.Collections;
using System.Numerics;
using PacManGame;

namespace PacManGame
{
    public enum ModeType
    {
        Chase,
        Scatter,
        Fright,
        Dead,
    }

    public enum GhostHouseState
    {
        Normal,
        Home,
        Enter,
        Leave,
    }

    public enum GhostType
    {
        Blinky,
        Pinky,
        Inky,
        Clyde,
    }

    public enum DiedTransitionState
    {
        None,
        JustDied,
        LateDied,
    }

    // up, left, down, right preference for tiles if all are same distance away from targetTile.
    public sealed class Ghost : Actor
    {
        private readonly Dictionary<ModeType, (int X, int Y)> modeTargetTiles;

        // Primary Mode state and Secondary House State
        public ModeType CurrentMode;
        public GhostHouseState HouseState;

        public PacMan PacMan;

        // Directional stuff
        private Vector2D pendingDirection = Vector2D.Zero;
        private int pendingTileX,
            pendingTileY;
        public (int X, int Y) ScatterTarget => modeTargetTiles[ModeType.Scatter];

        // Leaving House Conditions and variables
        public int DotLimit;

        // ghostType usages
        public GhostType ghostType;
        public Ghost Blinky = null!; // only Inky uses it, set by SetBlinky
        public bool HasDied;

        public DiedTransitionState DeathState;

        // movement flags
        public bool justDied;
        public bool isAlignedToDoor;
        public bool isThroughDoor;
        public bool canReverse;

        public Ghost(
            int TilePosX,
            int TilePosY,
            Board board,
            int ScatterTileX,
            int ScatterTileY,
            PacMan pacMan,
            GhostType ghostType
        )
            : base(TilePosX, TilePosY, board)
        {
            PacMan = pacMan;
            modeTargetTiles = new Dictionary<ModeType, (int X, int Y)>
            {
                { ModeType.Scatter, (ScatterTileX, ScatterTileY) },
                { ModeType.Chase, CalculateTargetTileForEachGhost() },
                { ModeType.Dead, Constants.Tiles.GhostHouseDoor }, //Representing DoorTile that ghosts will run to get to GhostHouse
            };
            DeathState = DiedTransitionState.None;
            this.ghostType = ghostType;
            Initialize();
        }

        public override void Initialize()
        {
            base.Initialize();

            direction = Vector2D.Left;
            CurrentMode = ModeType.Scatter;
            SetDotLimit();

            //clear all checks after reset
            DeathState = DiedTransitionState.None;
            justDied = false;
            isAlignedToDoor = false;
            isThroughDoor = false;
            canReverse = false;
            pendingDirection = Vector2D.Zero;
            pendingTileX = pendingTileY = int.MinValue;
            accumulator = 0;

            if (isGhostinHouse())
            {
                direction = ghostType.Equals(GhostType.Pinky) ? Vector2D.Down : Vector2D.Up;
                HouseState = GhostHouseState.Home;
            }
            else
            {
                direction = Vector2D.Left;
                HouseState = GhostHouseState.Normal;
            }
        }

        // TODO: refractor this function its too long so lint wont causee a problem
        public void Move(bool Frozen)
        {
            if (Frozen && !DeathState.Equals(DiedTransitionState.LateDied))
                return;

            (int TileX, int TileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
            // check Speed first
            CheckSpeedForGhost(TileX, TileY);
            int moveCount = GetStepsThisTick();
            for (int i = 0; i < moveCount; i++)
            {
                // Deal with anything related to Home States First
                if (HouseState.Equals(GhostHouseState.Home))
                {
                    if (
                        PacMan.EatenDotCounter >= DotLimit
                        && (PixelPosX, PixelPosY) == GetStartCords()
                    )
                    {
                        HouseState = GhostHouseState.Leave;
                    }
                    else
                    {
                        (int tileX, int tileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
                        direction = GhostLookAhead(tileX, tileY);
                        (PixelPosX, PixelPosY) = (PixelPosX + direction.X, PixelPosY + direction.Y);
                    }
                    return;
                }
                else if (HouseState.Equals(GhostHouseState.Leave))
                {
                    if (!isAlignedToDoor)
                    {
                        Vector2D ghostDirection = ghostType switch
                        {
                            GhostType.Inky => Vector2D.Right,
                            GhostType.Clyde => Vector2D.Left,
                            _ => Vector2D.Up,
                        };

                        if (
                            IsInsideDoor(
                                ghostDirection,
                                Constants.Tiles.GhostHouseCenter.X,
                                Constants.Tiles.GhostHouseCenter.Y
                            )
                        )
                            isAlignedToDoor = true; // lock it in — never re-check alignment again this trip
                    }
                    else
                    {
                        if (
                            HasExitedDoor(
                                Constants.Tiles.GhostHouseDoor.X,
                                Constants.Tiles.GhostHouseDoor.Y
                            )
                        )
                        {
                            direction = Vector2D.Left;
                            pendingDirection = Vector2D.Zero;
                            pendingTileX = pendingTileY = int.MinValue;
                            isAlignedToDoor = false;
                            HouseState = GhostHouseState.Normal;
                        }
                    }
                    return;
                }
                else if (HouseState.Equals(GhostHouseState.Enter))
                {
                    Vector2D ghostDirection = ghostType switch
                    {
                        GhostType.Inky => Vector2D.Right,
                        GhostType.Clyde => Vector2D.Left,
                        _ => Vector2D.Up,
                    };

                    if (!isAlignedToDoor)
                    {
                        (int DoortileX, int DoortileY) = modeTargetTiles[ModeType.Dead];
                        if (IsOutsideDoor(DoortileX, DoortileY))
                        {
                            isAlignedToDoor = true;
                            return;
                        }
                    }
                    else
                    {
                        if (!isThroughDoor)
                        {
                            if (
                                HasEnteredDoor(
                                    Constants.Tiles.GhostHouseCenter.X,
                                    Constants.Tiles.GhostHouseCenter.Y
                                )
                            )
                            {
                                isThroughDoor = true;
                                DeathState = DiedTransitionState.None;
                            }
                            return;
                        }
                        else
                        {
                            if (IsAtStartingPositions(ghostDirection.Reverse()))
                            {
                                isThroughDoor = false;
                                isAlignedToDoor = false;
                                CurrentMode = PacMan.schedule.GetCurrentMode();
                                if (ghostType.Equals(GhostType.Blinky))
                                    HouseState = GhostHouseState.Leave;
                                else
                                    HouseState = GhostHouseState.Home;
                                CurrentMode = PacMan.schedule.GlobalMode;
                                return;
                            }
                        }

                        return;
                    }
                }
                (TileX, TileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
                if ((PixelPosX, PixelPosY) == ConvertTileToPixel(TileX, TileY))
                {
                    modeTargetTiles[ModeType.Chase] = CalculateTargetTileForEachGhost();
                    // Arrived at the tile a previous decision was made for — commit it now
                    if (
                        TileX == pendingTileX
                        && TileY == pendingTileY
                        && !pendingDirection.Equals(Vector2D.Zero)
                    )
                        direction = pendingDirection;
                    int nextTileX = TileX + direction.X;
                    int nextTileY = TileY + direction.Y;
                    (nextTileX, nextTileY) = CheckForTunnelTile(nextTileX, nextTileY);
                    if (!CurrentMode.Equals(ModeType.Fright))
                        pendingDirection = NormalLookAhead(nextTileX, nextTileY);
                    else
                        pendingDirection = FrightLookAhead(nextTileX, nextTileY);
                    pendingTileX = nextTileX;
                    pendingTileY = nextTileY;
                }
                if (!direction.Equals(Vector2D.Zero))
                    (PixelPosX, PixelPosY) = CheckForTunnel(
                        PixelPosX + direction.X,
                        PixelPosY + direction.Y
                    );
            }
        }

        public bool IsAtStartingPositions(Vector2D direction)
        {
            this.direction = direction;
            if (ghostType.Equals(GhostType.Blinky))
                return true;
            if ((PixelPosX, PixelPosY) == GetStartCords())
                return true;
            (PixelPosX, PixelPosY) = (PixelPosX + direction.X, PixelPosY + direction.Y);
            return false;
        }

        public void CheckSpeedForGhost(int tileX, int tileY)
        {
            int Level = board.LEVEL;
            Tile currentTile = board.Grid[tileY, tileX];
            if (this.CurrentMode.Equals(ModeType.Dead))
                speed = Constants.Movement.DeadGhostSpeed;
            else if (currentTile.IsTunnel())
                speed = Levels.GetEntry(Level, Levels.GhostTunnelSpeed);
            else if (CurrentMode.Equals(ModeType.Fright))
                speed = Levels.GetEntry(Level, Levels.FrightGhostSpeed);
            else if (isCruiseElroyActivated())
                return;
            else if (this.HouseState.Equals(GhostHouseState.Home))
                speed = Constants.Movement.GhostHouseSpeed;
            else if (CurrentMode.Equals(ModeType.Chase) || CurrentMode.Equals(ModeType.Scatter))
                speed = Levels.GetEntry(Level, Levels.GhostSpeed);
        }

        public bool HasAlignedToDoor(Vector2D dir, int MiddleTileX, int MiddleTileY)
        {
            // GET PINKY'S TILE AND POSIITION AS REFERENCE
            (float RefPixelX, float RefPixelY) = ConvertTileToPixel(MiddleTileX, MiddleTileY);
            if ((PixelPosX, PixelPosY) == (RefPixelX + board.TileWidth / 2f, RefPixelY))
                return true;
            if (!dir.Equals(Vector2D.Zero))
                (PixelPosX, PixelPosY) = (PixelPosX + dir.X, PixelPosY + dir.Y);
            return false;
        }

        public bool IsOutsideDoor(int MiddleTileX, int MiddleTileY)
        {
            return HasAlignedToDoor(Vector2D.Zero, MiddleTileX, MiddleTileY);
        }

        public bool IsInsideDoor(Vector2D dir, int MiddleTileX, int MiddleTileY)
        {
            direction = dir;
            return HasAlignedToDoor(dir, MiddleTileX, MiddleTileY);
        }

        public bool HasExitedDoor(int MiddleTileX, int MiddleTileY)
        {
            direction = Vector2D.Up;
            return HasPassedDoor(Vector2D.Up, MiddleTileX, MiddleTileY);
        }

        public bool HasEnteredDoor(int MiddleTileX, int MiddleTileY)
        {
            direction = Vector2D.Down;
            return HasPassedDoor(Vector2D.Down, MiddleTileX, MiddleTileY);
        }

        public bool HasPassedDoor(Vector2D dir, int MiddleTileX, int MiddleTileY)
        {
            (float RefPixelX, float RefPixelY) = ConvertTileToPixel(MiddleTileX, MiddleTileY);
            if ((PixelPosX, PixelPosY) == (RefPixelX + board.TileWidth / 2f, RefPixelY))
                return true;
            (PixelPosX, PixelPosY) = (PixelPosX + dir.X, PixelPosY + dir.Y);
            return false;
        }

        public Vector2D FrightLookAhead(int tileX, int tileY)
        {
            var directions = new Vector2D[]
            {
                Vector2D.Up,
                Vector2D.Right,
                Vector2D.Down,
                Vector2D.Left,
            };
            // if not found at random first then go clockwise
            var randomDirection = directions[board.rng.Next(directions.Length)];
            if (
                !IsValidTile(tileX, tileY, randomDirection)
                || randomDirection.Equals(direction.Reverse())
            )
            {
                foreach (var dir in directions)
                {
                    if (canReverse)
                    {
                        canReverse = false;
                        return direction.Reverse();
                    }
                    if (dir.Equals(direction.Reverse()))
                        continue;
                    if (IsValidTile(tileX, tileY, dir))
                        return dir;
                }
            }
            return randomDirection;
        }

        public Vector2D NormalLookAhead(int tileX, int tileY)
        {
            // up, left, down, right -> is the order we need in intersection
            var directions = new Vector2D[]
            {
                Vector2D.Up,
                Vector2D.Left,
                Vector2D.Down,
                Vector2D.Right,
            };
            var viableDirections = new List<Vector2D>(4);

            foreach (var dir in directions)
            {
                if (canReverse)
                {
                    canReverse = false;
                    return direction.Reverse();
                }
                if (dir.Equals(direction.Reverse()))
                    continue;

                if (
                    board.Grid[tileY, tileX].IsRedZone()
                    && !CurrentMode.Equals(ModeType.Dead)
                    && dir.Equals(Vector2D.Up)
                )
                    continue;

                if (IsValidTile(tileX, tileY, dir))
                    viableDirections.Add(dir);
            }
            // deal with intersection of multiple and return 1 direction
            if (viableDirections.Count > 1)
                return Intersection(tileX, tileY, viableDirections);
            if (viableDirections.Count == 0)
                return Vector2D.Zero;
            else
                return viableDirections[0];
        }

        public Vector2D GhostLookAhead(int tileX, int tileY)
        {
            if (!ghostType.Equals(GhostType.Blinky))
            {
                if (IsValidTile(tileX, tileY, direction))
                    return direction;
                else
                    return direction.Reverse();
            }
            return Vector2D.Zero;
        }

        public Vector2D Intersection(int tileX, int tileY, List<Vector2D> viableDirections)
        {
            double low = double.MaxValue;
            Vector2D viableDirection = Vector2D.Zero;
            (int targetTileX, int targetTileY) = modeTargetTiles[CurrentMode];
            foreach (var dir in viableDirections)
            {
                double dist = Utils.EuclideanDistanceBetweenTiles(
                    tileX + dir.X,
                    tileY + dir.Y,
                    targetTileX,
                    targetTileY
                );
                if (dist < low)
                {
                    low = dist;
                    viableDirection = dir;
                }
            }
            return viableDirection;
        }

        public void UpdateMode(ModeType mode)
        {
            if (mode.Equals(ModeType.Scatter) && isCruiseElroyActivated())
                mode = ModeType.Chase;

            if (CurrentMode.Equals(ModeType.Dead) && mode.Equals(ModeType.Fright))
                return;
            if (
                CurrentMode.Equals(ModeType.Chase)
                && (mode.Equals(ModeType.Scatter) || mode.Equals(ModeType.Fright))
            )
                canReverse = true;
            else if (CurrentMode.Equals(ModeType.Scatter) && mode.Equals(ModeType.Chase))
                canReverse = true;
            CurrentMode = mode;
        }

        public void UpdateGhostHouseState(GhostHouseState state)
        {
            HouseState = state;
        }

        public (int TileX, int TileY) CalculateTargetTileForEachGhost()
        {
            if (HouseState.Equals(GhostHouseState.Leave))
            {
                return Constants.Tiles.GhostHouseDoor;
            }

            (int PacTileX, int PacTileY) = PacMan.GetPacManTile();
            if (ghostType.Equals(GhostType.Blinky))
            {
                return (PacTileX, PacTileY);
            }
            else if (ghostType.Equals(GhostType.Pinky))
            {
                return (
                    PacTileX + PacMan.direction.X * Constants.GhostAI.PinkyLookAheadTiles,
                    PacTileY + PacMan.direction.Y * Constants.GhostAI.PinkyLookAheadTiles
                );
            }
            else if (ghostType.Equals(GhostType.Inky))
            {
                PacTileX += PacMan.direction.X * Constants.GhostAI.InkyLookAheadTiles;
                PacTileY += PacMan.direction.Y * Constants.GhostAI.InkyLookAheadTiles;

                (int BlinkyTileX, int BlinkyTileY) = ConvertPixelToTile(
                    Blinky.PixelPosX,
                    Blinky.PixelPosY
                );

                int TargetTileX = PacTileX + (PacTileX - BlinkyTileX);
                int TargetTileY = PacTileY + (PacTileY - BlinkyTileY);

                return (TargetTileX, TargetTileY);
            }
            else
            {
                (int myTileX, int myTileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
                if (
                    Utils.ManhattanDistanceBetweenTiles(PacTileX, PacTileY, myTileX, myTileY)
                    > Constants.GhostAI.ClydeShyDistance
                )
                    return (PacTileX, PacTileY);
                else
                    return modeTargetTiles[ModeType.Scatter];
            }
        }

        public (int X, int Y) GetTargetForMode(ModeType mode)
        {
            if (mode.Equals(ModeType.Fright))
                return ConvertPixelToTile(PixelPosX, PixelPosY);
            return modeTargetTiles[mode];
        }

        public bool isGhostinHouse()
        {
            (int TileX, int TileY) = ConvertPixelToTile(PixelPosX, PixelPosY);
            return board.Grid[TileY, TileX].IsGhostHouse();
        }

        public void SetBlinky(Ghost blinky)
        {
            Blinky = blinky;
        }

        public bool isCruiseElroyActivated()
        {
            if (ghostType.Equals(GhostType.Blinky))
            {
                if (board.RemainingDots <= Levels.GetEntry(board.LEVEL, Levels.Elroy2DotsLeft))
                {
                    speed = Levels.GetEntry(board.LEVEL, Levels.Elroy2Speed);
                    return true;
                }
                else if (board.RemainingDots <= Levels.GetEntry(board.LEVEL, Levels.Elroy1DotsLeft))
                {
                    speed = Levels.GetEntry(board.LEVEL, Levels.Elroy1Speed);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        public void SetDotLimit()
        {
            switch (ghostType)
            {
                case GhostType.Inky:
                    DotLimit = Levels.GetEntry(board.LEVEL, Levels.InkyLocalDotLimit);
                    break;
                case GhostType.Clyde:
                    DotLimit = Levels.GetEntry(board.LEVEL, Levels.ClydeLocalDotLimit);
                    break;
                default:
                    DotLimit = 0;
                    break;
            }
        }
    }
}
