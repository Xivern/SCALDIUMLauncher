

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente les arguments de lancement pour Minecraft.
    /// </summary>
    public class LaunchArguments
    {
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
        /// liste des arguments par défaut de lancement pour Minecraft.
        /// </summary>
        private List<string> _arguments = new List<string>
        {
            "-jar",
            "minecraft.jar"
        };

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="LaunchArguments"/> avec la configuration de lancement spécifiée.
        /// </summary>
        /// <param name="configuration"></param>
        public LaunchArguments(LaunchConfiguration configuration)
        {
            _arguments.Add($"-Xmx{configuration.MaximumMemory}M");
        }

        /// <summary>
        /// Retourne les arguments de lancement sous forme de chaîne de caractères pour la ligne de commande.
        /// </summary>
        /// <returns></returns>
        public string ToCommandLine()
        {
            return string.Join(" ", _arguments);
        }
    }
}