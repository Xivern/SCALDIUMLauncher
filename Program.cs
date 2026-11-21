using LauncherMinecraftConsoleVersion.Core;
using LauncherMinecraftConsoleVersion.Game;
using LauncherMinecraftConsoleVersion.Minecraft;
using LauncherMinecraftConsoleVersion.Player;

namespace LauncherMinecraftConsoleVersion
{
    public class Program
    {
        public static async Task Main()
        {
            Launcher launcher = new Launcher();
            PlayerProfile player = new PlayerProfile("Steve");

            Console.WriteLine($"Pseudo : {player.Username}");
            Console.WriteLine($"UUID : {player.UUID}");

            await launcher.Run();
        }
    }
}