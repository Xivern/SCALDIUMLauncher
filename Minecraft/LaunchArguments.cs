
using System;
using System.Collections.Generic;
using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente les arguments de lancement pour Minecraft.
    /// </summary>
    public class LaunchArguments
    {
        private readonly List<string> _arguments = new List<string>();      // Liste des arguments de lancement pour Minecraft

        /// <summary>
        /// Obtient les arguments de lancement pour Minecraft.
        /// </summary>
        public IReadOnlyList<string> Arguments
        {
            get
            {
                return _arguments;
            }
        }

        /// <summary>
        /// Initialise les arguments de lancement de Minecraft.
        /// </summary>
        public LaunchArguments(LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {
            string nativesPath = gameDirectory.NativesPath(metadata.Id);
            
            _arguments.Add($"-Djava.library.path=\"{nativesPath}\"");               // Indique à Java où trouver les DLL natives.            
            _arguments.Add($"-Xmx{configuration.MaximumMemory}M");                  // Mémoire maximale allouée à Minecraft.
        }

        /// <summary>
        /// Retourne les arguments sous forme de chaîne.
        /// </summary>
        public string ToCommandLine()
        {
            return string.Join(" ", _arguments);
        }
    }
}