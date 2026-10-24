using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class ClasspathBuilder
    {
        private readonly GameDirectory _gameDirectory;          // Instance de GameDirectory pour gérer le répertoire du jeu Minecraft

        /// <summary>
        /// Initialise une nouvelle instance de la classe ClasspathBuilder avec le répertoire du jeu spécifié.
        /// </summary>
        /// <param name="gameDirectory"></param>
        public ClasspathBuilder(GameDirectory gameDirectory)
        {
            _gameDirectory = gameDirectory;
        }

        /// <summary>
        /// Construit le classpath pour une version spécifique de Minecraft en utilisant les bibliothèques et les chemins de fichiers appropriés.
        /// </summary>
        /// <param name="artifact"></param>
        /// <returns></returns>
        public string GetLibraryPath(MinecraftLibraryArtifact artifact)
        {
            return Path.Combine(_gameDirectory.LibrariesPath, artifact.Path.Replace('/', Path.DirectorySeparatorChar));
        }
    }
}