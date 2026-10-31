using System.Collections.Generic;
using System.IO;
using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente les arguments de lancement pour Minecraft.
    /// </summary>
    public class LaunchArguments
    {
        #region Champs privée
        private readonly List<string> _arguments = new List<string>();      // Liste des arguments de lancement pour Minecraft
        #endregion

        #region Champs publique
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
        #endregion

        #region Constructeurs
        /// <summary>
        /// Initialise une nouvelle instance de la classe <voir cref="LaunchArguments"/> avec la configuration de lancement, le répertoire du jeu et les métadonnées de la version Minecraft.
        /// </summary>
        public LaunchArguments(LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {            
            string nativesPath = gameDirectory.NativesPath(metadata.Id);

            // 1. Définir le dossier des bibliothèques natives.
            _arguments.Add($"-Djava.library.path={nativesPath}");

            // 2. Définir la mémoire maximale allouée à Minecraft.
            _arguments.Add($"-Xmx{configuration.MaximumMemory}M");  
            
            // 3. Construire le classpath.
            ClasspathBuilder classpathBuilder = new ClasspathBuilder(gameDirectory);    
            string classpath = classpathBuilder.BuildClasspathString(metadata);

            // 4. Ajouter le classpath aux arguments Java.
            _arguments.Add("-cp");
            _arguments.Add(classpath);

            // 5. Ajouter la classe principale de Minecraft.
            _arguments.Add(metadata.MainClass);
        }
        #endregion
    }
}