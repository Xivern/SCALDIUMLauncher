using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using LauncherMinecraftConsoleVersion.Game;
using LauncherMinecraftConsoleVersion.Player;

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

            // 2. Ajouter les arguments JVM.
            AddJvmArguments(metadata, gameDirectory, classpath);

            // 3. Définir la mémoire maximale.
            _arguments.Add($"-Xmx{configuration.MaximumMemory}M");

            // 4. Ajouter la classe principale.
            _arguments.Add(metadata.MainClass);

            // 5. Ajouter les arguments du jeu.
            AddGameArguments(configuration, gameDirectory, metadata);

            if (ContainsUnresolvedVariables())
            {
                throw new InvalidOperationException("Certains arguments Minecraft contiennent des variables non remplacées.");
            }
        }
        #endregion

        #region Méthodes privées

        /// <summary>
        /// Vérifie si la liste des arguments contient des variables non résolues.
        /// </summary>
        /// <returns></returns>
        private bool ContainsUnresolvedVariables()
        {
            foreach (string argument in _arguments)
            {
                if (argument.Contains("${", StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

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
            argument = argument.Replace("${library_directory}", gameDirectory.LibrariesPath);
            argument = argument.Replace("${classpath_separator}", Path.PathSeparator.ToString());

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

            Dictionary<string, bool> features = new Dictionary<string, bool>
            {
                { "has_custom_resolution", false },
                { "is_demo_user", false },
                { "has_quick_plays_support", false },
                { "is_quick_play_singleplayer", false },
                { "is_quick_play_multiplayer", false },
                { "is_quick_play_realms", false }
            };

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

        /// <summary>
        /// Ajoute les arguments du jeu définis dans les métadonnées Minecraft.
        /// </summary>
        private void AddGameArguments(LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {
            if (metadata.Arguments == null)
                return;

            MinecraftArgumentRuleEvaluator evaluator = new MinecraftArgumentRuleEvaluator();

            Dictionary<string, bool> features = new Dictionary<string, bool>
            {
                { "has_custom_resolution", false },
                { "is_demo_user", false },
                { "has_quick_plays_support", false },
                { "is_quick_play_singleplayer", false },
                { "is_quick_play_multiplayer", false },
                { "is_quick_play_realms", false }
            };

            foreach (JsonElement element in metadata.Arguments.Game)
            {
                if (element.ValueKind == JsonValueKind.String)
                {
                    AddGameArgumentValue(element, configuration, gameDirectory, metadata);
                    continue;
                }

                if (element.ValueKind != JsonValueKind.Object)
                    continue;

                MinecraftArgumentRule? argument = JsonSerializer.Deserialize<MinecraftArgumentRule>(element.GetRawText());

                if (argument == null)
                    continue;

                bool allowed = evaluator.IsAllowed(argument.Rules, features);

                if (allowed)
                {
                    AddGameArgumentValue(argument.Value, configuration, gameDirectory, metadata);
                }
            }
        }

        /// <summary>
        /// Ajoute un argument du jeu après remplacement de ses variables.
        /// </summary>
        private void AddGameArgumentValue(JsonElement value, LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {
            if (value.ValueKind == JsonValueKind.String)
            {
                string? argument = value.GetString();

                if (!string.IsNullOrWhiteSpace(argument))
                {
                    argument = ReplaceGameVariables(argument, configuration, gameDirectory, metadata);
                    _arguments.Add(argument);
                }
            }
            else if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement element in value.EnumerateArray())
                {
                    AddGameArgumentValue(element, configuration, gameDirectory, metadata);
                }
            }
        }

        /// <summary>
        /// Remplace les variables des arguments du jeu par leurs valeurs réelles.
        /// </summary>
        private string ReplaceGameVariables(string argument, LaunchConfiguration configuration, GameDirectory gameDirectory, MinecraftVersionMetadata metadata)
        {
            PlayerProfile player = configuration.Player;

            argument = argument.Replace("${auth_player_name}", player.Username);
            argument = argument.Replace("${auth_uuid}", player.UUID);
            argument = argument.Replace("${auth_access_token}", player.AccessToken);
            argument = argument.Replace("${user_type}", player.UserType);

            argument = argument.Replace("${version_name}", metadata.Id);
            argument = argument.Replace("${version_type}", metadata.Type);

            argument = argument.Replace("${game_directory}", gameDirectory.RootPath);
            argument = argument.Replace("${assets_root}", gameDirectory.AssetsPath);
            argument = argument.Replace("${assets_index_name}", metadata.AssetIndex?.Id ?? metadata.Assets);

            argument = argument.Replace("${user_properties}", "{}");
            argument = argument.Replace("${clientid}", player.ClientId);
            argument = argument.Replace("${auth_xuid}", player.Xuid);

            return argument;
        }
        #endregion
    }
}