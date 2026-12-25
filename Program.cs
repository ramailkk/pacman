using System.Runtime.InteropServices;
using Raylib_cs;

namespace PacManGame
{
    /// <summary>Desktop start-up: opens the window and runs the game until it ends.</summary>
    static class Program
    {
        static void Main()
        {
            Game.Initialize();
            Image icon = Raylib.LoadImage(Constants.Paths.Icon);
            Raylib.SetWindowIcon(icon);
            Raylib.UnloadImage(icon);
            Raylib.SetTargetFPS(Constants.Display.TargetFps);
            EnableDarkTitleBar();

            Game.NewGame();
            while (!Raylib.WindowShouldClose() && Game.UpdateFrame()) { }

            Renderer.UnloadBoardTexture();
            Raylib.CloseWindow();
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attribute,
            ref int value,
            int valueSize
        );

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        static unsafe void EnableDarkTitleBar()
        {
            if (!OperatingSystem.IsWindows())
                return;
            IntPtr hwnd = (IntPtr)Raylib.GetWindowHandle();
            int enabled = 1;
            _ = DwmSetWindowAttribute(
                hwnd,
                DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref enabled,
                sizeof(int)
            );
        }
    }
}
