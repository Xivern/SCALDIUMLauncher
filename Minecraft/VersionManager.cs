using System;
using System.Collections.Generic;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Gère les versions de Minecraft disponibles dans le launcher.
    /// </summary>
    public class VersionManager
    {
        /// <summary>
        /// Liste des versions de Minecraft disponibles dans le launcher.
        /// </summary>
        private readonly List<MinecraftVersion> _versions = new List<MinecraftVersion>
        {
        new MinecraftVersion("1.21.8"),
        new MinecraftVersion("1.21.5"),
        new MinecraftVersion("1.20.1"),
        new MinecraftVersion("1.19.4")
        };

        /// <summary>
        /// Retourne la liste des versions de Minecraft disponibles dans le launcher.
        /// </summary>
        /// <returns>La liste des versions de Minecraft disponibles.</returns>
        public IReadOnlyList<MinecraftVersion> GetVersions()
        {
            return _versions;
        }
    }
}
