using System;
using System.Collections.Generic;
using System.IO;
using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class ClasspathBuilder
    {
        private readonly GameDirectory _gameDirectory;                      // Instance de GameDirectory pour gérer les chemins de fichiers et de dossiers spécifiques au jeu.

        /// <summary>
        /// Initialise une nouvelle instance de la classe ClasspathBuilder avec le répertoire du jeu spécifié.
        /// </summary>
        /// <param name="gameDirectory"></param>
        public ClasspathBuilder(GameDirectory gameDirectory)
        {
            _gameDirectory = gameDirectory;
        }

        /// <summary>
        /// Construit le chemin d'accès complet à une bibliothèque Minecraft en fonction de son artefact et du répertoire des bibliothèques du jeu.
        /// </summary>
        /// <param name="artifact"></param>
        /// <returns></returns>
        public string GetLibraryPath(MinecraftLibraryArtifact artifact)
        {
            return Path.Combine(_gameDirectory.LibrariesPath, artifact.Path.Replace('/',Path.DirectorySeparatorChar));
        }

        /// <summary>
        /// Construit la liste des chemins d'accès aux bibliothèques Minecraft et au fichier client en fonction des métadonnées de la version spécifiée.
        /// </summary>
        /// <param name="metadata"></param>
        /// <returns></returns>
        public List<string> BuildClasspath(MinecraftVersionMetadata metadata)
        {
            List<string> classpath = new List<string>();
            LibraryRuleEvaluator ruleEvaluator = new LibraryRuleEvaluator();

            // Ajouter les bibliothèques autorisées et compatibles avec l'architecture du système.
            foreach (MinecraftLibrary library in metadata.Libraries)
            {
                // Ignorer les bibliothèques incompatibles avec le système.
                if (!ruleEvaluator.IsAllowed(library))
                    continue;

                // Ignorer les bibliothèques incompatibles avec l'architecture du système.
                if (!ruleEvaluator.IsArchitectureCompatible(library))
                    continue;

                // Ignorer les bibliothèques natives, car elles sont extraites séparément.
                if (library.Name.Contains(":natives-",StringComparison.Ordinal))
                    continue;

                // Obtenir le chemin d'accès à la bibliothèque.
                MinecraftLibraryArtifact? artifact = library.Downloads?.Artifact;
                if (artifact == null || string.IsNullOrWhiteSpace(artifact.Path))
                    continue;

                string libraryPath = GetLibraryPath(artifact);

                // N'ajouter que les fichiers présents sur le disque.
                if (File.Exists(libraryPath))
                {
                    classpath.Add(libraryPath);
                }
            }

            // Ajouter le fichier client Minecraft.
            string clientPath = _gameDirectory.GetVersionClientPath(metadata.Id);

            if (File.Exists(clientPath))
            {
                classpath.Add(clientPath);
            }
            else
            {
                Console.WriteLine( $"Attention : fichier client absent : {clientPath}");
            }

            return classpath;
        }

        /// <summary>
        /// Construit une chaîne de chemin d'accès complète pour le classpath Minecraft en fonction des métadonnées de la version spécifiée, en utilisant le séparateur de chemin approprié pour le système d'exploitation.
        /// </summary>
        /// <param name="metadata"></param>
        /// <returns></returns>
        public string BuildClasspathString(MinecraftVersionMetadata metadata)
        {
            List<string> classpath = BuildClasspath(metadata);

            return string.Join(Path.PathSeparator,classpath);
        }
    }
}