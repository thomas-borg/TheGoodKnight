using System;
using SplashKitSDK;

namespace TheGoodKnight
{
    public class Program
    {
    public static void Main()
    {
      Window gameWindow = new Window("The Good Knight", 800, 600);
      TheGoodKnight TheGoodKnight = new TheGoodKnight(gameWindow);

      while (!TheGoodKnight.Quit && !gameWindow.CloseRequested)
      {
        SplashKit.ProcessEvents();
        TheGoodKnight.HandleInput();
        TheGoodKnight.Update();
        TheGoodKnight.Draw();
        SplashKit.Delay(16); // Run at 60fps

      }
    }
    }
}
