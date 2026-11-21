using System;
using System.Text.Json;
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
        /// Construit les arguments de lancement pour Minecraft en fonction de la configuration, du répertoire du jeu et des métadonnées de la version Minecraft.
        /// </summary>
        public LaunchArguments(LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {
            // 1. Construire le classpath.
            ClasspathBuilder classpathBuilder = new ClasspathBuilder(gameDirectory);
            string classpath = classpathBuilder.BuildClasspathString(metadata);

            // 2. Ajouter les arguments JVM définis dans les métadonnées.
            AddJvmArguments(metadata, gameDirectory, classpath);

            // 3. Définir la mémoire maximale.
            _arguments.Add($"-Xmx{configuration.MaximumMemory}M");

            // 4. Ajouter la classe principale.
            _arguments.Add(metadata.MainClass);
        }
        #endregion

        #region Méthodes privées
        /// <summary>
        /// Ajoute un argument à la liste des arguments de lancement en remplaçant les variables par leurs valeurs réelles.
        /// </summary>
        /// <param name="value">La valeur de l'argument à ajouter.</param>
        /// <param name="gameDirectory">Le répertoire du jeu.</param>
        /// <param name="metadata">Les métadonnées de la version Minecraft.</param>
        /// <param name="classpath">Le classpath.</param>
        private void AddArgumentValue(JsonElement value, GameDirectory gameDirectory, MinecraftVersionMetadata metadata, string classpath)
        {
            if (value.ValueKind == JsonValueKind.String)
            {
                string? argument = value.GetString();

                if (!string.IsNullOrWhiteSpace(argument))
                {
                    argument = ReplaceVariables(argument, gameDirectory, metadata, classpath);
                    _arguments.Add(argument);
                }
            }
            else if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement element in value.EnumerateArray())
                {
                    AddArgumentValue(element, gameDirectory, metadata, classpath);
                }
            }
        }

        /// <summary>
        /// Remplace les variables présentes dans un argument JVM par leurs valeurs réelles.
        /// </summary>
        private string ReplaceVariables(string argument, GameDirectory gameDirectory, MinecraftVersionMetadata metadata, string classpath)
        {
            string nativesPath = gameDirectory.NativesPath(metadata.Id);

            argument = argument.Replace("${natives_directory}", nativesPath);
            argument = argument.Replace("${classpath}", classpath);
            argument = argument.Replace("${launcher_name}", "SCALDIUM");
            argument = argument.Replace("${launcher_version}", "1.0.0");

            return argument;
        }

        /// <summary>
        /// Ajoute les arguments JVM conditionnels à la liste des arguments de lancement en fonction des métadonnées de la version Minecraft.
        /// </summary>
        /// <param name="metadata"></param>
        private void AddJvmArguments(MinecraftVersionMetadata metadata, GameDirectory gameDirectory, string classpath)
        {
            if (metadata.Arguments == null)
                return;

            MinecraftArgumentRuleEvaluator evaluator = new MinecraftArgumentRuleEvaluator();

            // Fonctionnalités activées pour ce lancement.
            Dictionary<string, bool> features = new Dictionary<string, bool>();

            foreach (JsonElement element in metadata.Arguments.JVM)
            {
                // Argument simple : une chaîne de caractères.
                if (element.ValueKind == JsonValueKind.String)
                {
                    AddArgumentValue(element, gameDirectory, metadata, classpath);
                    continue;
                }

                // Argument conditionnel : un objet contenant rules et value.
                if (element.ValueKind != JsonValueKind.Object)
                    continue;

                MinecraftArgumentRule? argument = JsonSerializer.Deserialize<MinecraftArgumentRule>( element.GetRawText());

                if (argument == null)
                    continue;

                bool allowed = evaluator.IsAllowed(argument.Rules, features);

                if (allowed)
                {
                    AddArgumentValue(argument.Value, gameDirectory, metadata, classpath);
                }
            }
        }
        #endregion
    }
}