using System.Collections.Generic;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Gère les versions de Minecraft disponibles dans le launcher.
    /// </summary>
    public class VersionManager
    {
        /// <summary>
        /// Obtient la version par défaut de Minecraft dans le launcher.
        /// </summary>
        public MinecraftVersion DefaultVersion { get; }
        /// <summary>
        /// Obtient la version de Minecraft actuellement sélectionnée dans le launcher.
        /// </summary>
        public MinecraftVersion SelectedVersion { get; private set; }
        /// <summary>
        /// Liste des versions de Minecraft disponibles dans le launcher.
        /// </summary>
        private readonly List<MinecraftVersion> _versions = new List<MinecraftVersion> 
        {
        new MinecraftVersion("1.21.1")
        };


        /// <summary>
        /// Retourne la liste des versions de Minecraft disponibles dans le launcher.
        /// </summary>
        /// <returns>La liste des versions de Minecraft disponibles.</returns>
        public IReadOnlyList<MinecraftVersion> GetVersions()
        {
            return _versions;
        }

        /// <summary>
        /// Initialise le gestionnaire de versions et sélectionne la version par défaut.
        /// </summary>
        public VersionManager()
        {
            DefaultVersion = _versions[0];
            SelectedVersion = DefaultVersion;
        }

        /// <summary>
        /// Sélectionne une version de Minecraft parmi les versions disponibles.
        /// </summary>
        /// <param name="version">La version de Minecraft à sélectionner.</param>
        /// <returns>
        /// True si la version existe et a été sélectionnée,
        /// false sinon.
        /// </returns>
        public bool SelectVersion(MinecraftVersion version)
        {
            foreach (MinecraftVersion availableVersion in _versions)
            {
                if (availableVersion.Id == version.Id)
                {
                    SelectedVersion = availableVersion;
                    return true;
                }
            }

            return false;
        }
    }
}
