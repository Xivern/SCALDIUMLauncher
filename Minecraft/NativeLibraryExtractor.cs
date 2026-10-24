
using System;
using System.IO;
using System.IO.Compression;
using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class NativeLibraryExtractor
    {
        private readonly GameDirectory _gameDirectory;          // Instance de GameDirectory pour gérer les chemins de fichiers et de dossiers spécifiques au jeu.

        /// <summary>
        /// Initialise une nouvelle instance de la classe NativeLibraryExtractor avec le répertoire du jeu spécifié.
        /// </summary>
        /// <param name="gameDirectory"></param>
        public NativeLibraryExtractor(GameDirectory gameDirectory)
        {
            _gameDirectory = gameDirectory;
        }

        /// <summary>
        /// Extrait les fichiers natifs Windows (DLL) des bibliothèques Minecraft autorisées et compatibles avec l'architecture du système, 
        /// en fonction des métadonnées de la version spécifiée. Les fichiers DLL extraits sont placés dans le répertoire "natives" spécifique à la version.
        /// </summary>
        /// <param name="metadata"></param>
        public void ExtractWindowsNatives(MinecraftVersionMetadata metadata)
        {
            string nativesPath = _gameDirectory.NativesPath(metadata.Id);
            Directory.CreateDirectory(nativesPath);
            LibraryRuleEvaluator ruleEvaluator = new LibraryRuleEvaluator();
            int extractedCount = 0;

            foreach (MinecraftLibrary library in metadata.Libraries)
            {
                if (!ruleEvaluator.IsAllowed(library))
                    continue;

                if (!ruleEvaluator.IsArchitectureCompatible(library))
                    continue;

                if (!library.Name.EndsWith(":natives-windows",StringComparison.Ordinal))
                {
                    continue;
                }

                MinecraftLibraryArtifact? artifact = library.Downloads?.Artifact;

                if (artifact == null || string.IsNullOrWhiteSpace(artifact.Path))
                {
                    continue;
                }

                string jarPath = Path.Combine( _gameDirectory.LibrariesPath, artifact.Path.Replace('/',Path.DirectorySeparatorChar));

                if (!File.Exists(jarPath))
                {
                    Console.WriteLine($"JAR natif introuvable : {jarPath}");
                    continue;
                }

                using FileStream fileStream = File.OpenRead(jarPath);
                using ZipArchive archive = new ZipArchive(fileStream, ZipArchiveMode.Read);

                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (!entry.FullName.EndsWith(".dll",StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // On ne conserve que le nom du fichier sans les dossiers éventuellement présents dans le JAR.
                    string fileName = Path.GetFileName(entry.FullName);

                    if (string.IsNullOrWhiteSpace(fileName))
                        continue;

                    string destinationPath = Path.Combine(nativesPath, fileName);

                    using Stream input = entry.Open();
                    using FileStream output = File.Create(destinationPath);

                    input.CopyTo(output);
                    extractedCount++;

                    Console.WriteLine($"DLL extraite : {fileName}");
                }
            }

            Console.WriteLine($"{extractedCount} fichier(s) DLL extrait(s) dans : {nativesPath}");
        }
    }
}
