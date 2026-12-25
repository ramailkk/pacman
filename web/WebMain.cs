using System.Runtime.InteropServices.JavaScript;
using Raylib_cs;

namespace PacManGame
{
    // Browser entry point. A web page can't block in a while loop, so main.js calls Frame()
    // once per 60 FPS step instead. Everything else is the same code as the desktop game.
    static partial class Program
    {
        static void Main() { }

        [JSExport]
        internal static void Start(int savedHighScore)
        {
            Raylib.SetTraceLogLevel(TraceLogLevel.Warning); // keep the browser console quiet
            Init();
            NewGame();
            board.HighScore = Math.Max(board.HighScore, savedHighScore);
        }

        [JSExport]
        internal static void Frame()
        {
            if (!UpdateFrame())
                NewGame();
        }

        [JSExport]
        internal static int GetHighScore() => board.HighScore;
    }
}
