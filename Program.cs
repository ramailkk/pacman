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

        [JSExport]
        internal static int GetHighScore() => Game.HighScore;
    }
}
