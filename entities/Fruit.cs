namespace PacManGame
{
    public enum FruitType
    {
        Cherries,
        Strawberry,
        Peach,
        Apple,
        Grapes,
        Galaxian,
        Bell,
        Key,
    }

    public class Fruit
    {
        public float PixelPosX;
        public float PixelPosY;
        public int FruitTimer;
        public bool IsActive { get; private set; }
        public int PointsTimer;
        public Random random;
        public Board Board;
        public bool hasShown1;
        public bool hasShown2;

        public Fruit(int tilePosX, int tilePosY, Board board)
        {
            Board = board;
            (PixelPosX, PixelPosY) = ConvertTileToPixel(tilePosX, tilePosY);
            PixelPosX += Board.TileWidth / 2f;
            IsActive = false;
            FruitTimer = 0;
            random = new Random();
        }

        public void Update()
        {
            if (!IsActive)
            {
                if (
                    Board.TotalDots - Board.RemainingDots
                        == Constants.FruitBonus.FirstSpawnDotsEaten
                    && !hasShown1
                )
                {
                    hasShown1 = true;
                    SetActive();
                }
                else if (
                    Board.TotalDots - Board.RemainingDots
                        == Constants.FruitBonus.SecondSpawnDotsEaten
                    && !hasShown2
                )
                {
                    hasShown2 = true;
                    SetActive();
                }
            }
            else
            {
                if (FruitTimer > 0)
                    FruitTimer--;
                else
                    SetInActive(false);
            }
            if (PointsTimer > 0)
                PointsTimer--;
        }

        public void ResetForNextLevel()
        {
            SetInActive(false);
            FruitTimer = 0;
            hasShown1 = false;
            hasShown2 = false;
        }

        public void SetActive()
        {
            PointsTimer = 0;
            IsActive = true;
            FruitTimer = (int)(
                (
                    Constants.FruitBonus.MinVisibleSeconds
                    + random.NextDouble() * Constants.FruitBonus.VisibleJitterSeconds
                ) * Constants.Display.TargetFps
            );
        }

        public void SetInActive(bool isEaten)
        {
            IsActive = false;
            if (isEaten)
                PointsTimer = Constants.FruitBonus.PointsDisplayFrames;
        }

        public (float pixelX, float pixelY) ConvertTileToPixel(int tileX, int tileY)
        {
            return (
                (tileX * Board.TileWidth) + (Board.TileWidth / 2f),
                (tileY * Board.TileHeight) + (Board.TileHeight / 2f)
            );
        }
    }
}
