
using LauncherMinecraftConsoleVersion.Minecraft;

namespace LauncherMinecraftConsoleVersion;

public class Program
{
    public static async Task Main()
    {
        VersionManifestManager manager = new VersionManifestManager();

        await manager.DownloadVersionMetadataAsync("1.21.1");

        Console.WriteLine("Appuie sur une touche pour quitter.");
        Console.ReadKey();
    }
}