using System.Globalization;

namespace PacManGame
{
    static class Messages
    {
        // Builds a (col,row) -> char map for a horizontal string starting at (startCol, startRow), one character per column.
        public static Dictionary<(int col, int row), char> BuildMessage(
            string text,
            int startCol,
            int startRow
        )
        {
            var map = new Dictionary<(int col, int row), char>();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ')
                    continue;

                map[(startCol + i, startRow)] = text[i];
            }
            return map;
        }

        public static readonly Dictionary<(int col, int row), char> Ready = BuildMessage(
            "READY!",
            11,
            20
        );
        public static readonly Dictionary<(int col, int row), char> Paused = BuildMessage(
            "PAUSED!",
            11,
            20
        );
        public static readonly Dictionary<(int col, int row), char> GameOver = BuildMessage(
            "GAME  OVER",
            9,
            20
        );
        public static readonly Dictionary<(int col, int row), char> PlayerOne = BuildMessage(
            "PLAYER ONE",
            9,
            14
        );
        public static readonly Dictionary<(int col, int row), char> OneUp = BuildMessage(
            "1UP",
            2,
            0
        );
        public static readonly Dictionary<(int col, int row), char> TwoUp = BuildMessage(
            "2UP",
            22,
            0
        );
        public static readonly Dictionary<(int col, int row), char> HighScore = BuildMessage(
            "HIGH SCORE",
            7,
            0
        );

        public static readonly Dictionary<(int col, int row), char> Credit = BuildMessage(
            "CREDIT",
            0,
            35
        );
        public static readonly Dictionary<(int col, int row), char> ScoreLabel = BuildMessage(
            "SCORE",
            3,
            1
        );
        public static readonly Dictionary<(int col, int row), char> MyMessage = BuildMessage(
            "LOVE FROM",
            19,
            0
        );
        public static readonly Dictionary<(int col, int row), char> MyName = BuildMessage(
            "RAMAIL",
            21,
            1
        );

        public static Dictionary<(int col, int row), char> GetScore(int score, int col, int row)
        {
            string scoreString = score.ToString(CultureInfo.InvariantCulture);
            int boardColumns = Levels.board[0].Length;
            if (scoreString.Length > Math.Abs(col - boardColumns))
            {
                col = boardColumns - scoreString.Length;
            }
            return BuildMessage(scoreString, col, row);
        }
    }
}
