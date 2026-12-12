
namespace LauncherMinecraftConsoleVersion.Minecraft
{
    using LauncherMinecraftConsoleVersion.Player;

    /// <summary>
    /// Regroupe les paramètres nécessaires au lancement de Minecraft.
    /// </summary>
    public class LaunchConfiguration
    {
        #region Champs publiques

        public MinecraftVersion Version { get; }

        public PlayerProfile Player { get; }

        public int MaximumMemory { get; }

        #endregion

        #region Constructeur

        public LaunchConfiguration(MinecraftVersion version, PlayerProfile player)
        {
            Version = version;
            Player = player;
            MaximumMemory = 4096;
        }

        #endregion
    }
}