using LauncherMinecraftConsoleVersion.Core;
using LauncherMinecraftConsoleVersion.Game;
using LauncherMinecraftConsoleVersion.Minecraft;

namespace LauncherMinecraftConsoleVersion
{
    public class Program
    {
        public static async Task Main()
        {
            Launcher launcher = new Launcher();

            await launcher.Run();
        }
    }
}