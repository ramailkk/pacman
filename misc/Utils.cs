namespace PacManGame
{
    public static class Utils
    {
        public static int ManhattanDistanceBetweenTiles(
            int TileX,
            int TileY,
            int targetTileX,
            int targetTileY
        )
        {
            return Math.Abs(TileX - targetTileX) + Math.Abs(TileY - targetTileY);
        }

        public static int SquaredEuclideanDistanceBetweenTiles(
            int TileX,
            int TileY,
            int targetTileX,
            int targetTileY
        )
        {
            int dx = TileX - targetTileX;
            int dy = TileY - targetTileY;
            return dx * dx + dy * dy;
        }

        public static double EuclideanDistanceBetweenTiles(
            int TileX,
            int TileY,
            int targetTileX,
            int targetTileY
        )
        {
            int dx = TileX - targetTileX;
            int dy = TileY - targetTileY;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
