using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace FishTank;

public static class Program
{
    public static void Main()
    {
        var settings = new NativeWindowSettings
        {
            ClientSize = new Vector2i(800, 600),
            Title = "Fish Tank",
            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Core,
            WindowBorder = WindowBorder.Fixed,
        };

        using var game = new Game(GameWindowSettings.Default, settings);
        game.Run();
    }
}