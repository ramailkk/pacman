using System.Runtime.InteropServices.JavaScript;
using Raylib_cs;

namespace PacManGame
{
    /// <summary>
    /// Browser start-up. A web page can't block in a loop, so wwwroot/main.js calls these.
    /// </summary>
    static partial class Program
    {
        static void Main() { }

        [JSExport]
        internal static void Start(int savedHighScore)
        {
            Raylib.SetTraceLogLevel(TraceLogLevel.Warning); // keep the browser console quiet
            Game.Initialize();
            Game.NewGame();
            Game.HighScore = Math.Max(Game.HighScore, savedHighScore);
        }

        [JSExport]
        internal static void Frame()
        {
            if (!Game.UpdateFrame())
                Game.NewGame();
        }

        /// <summary>A swipe: one of x and y is -1 or 1, the other is 0. Down is positive.</summary>
        [JSExport]
        internal static void Steer(int x, int y) => Game.Steer(new Vector2D(x, y));

        [JSExport]
        internal static int GetHighScore() => Game.HighScore;
    }
}
