using LauncherMinecraftConsoleVersion.Game;
using LauncherMinecraftConsoleVersion.Minecraft;

namespace LauncherMinecraftConsoleVersion;

public class Program
{
    public static async Task Main()
    {
        GameDirectory gameDirectory = new GameDirectory();
        VersionManifestManager manager = new VersionManifestManager(gameDirectory);

        await manager.DownloadVersionMetadataAsync("1.21.1");

        Console.WriteLine("Appuie sur une touche pour quitter.");
        Console.ReadKey();
    }
}