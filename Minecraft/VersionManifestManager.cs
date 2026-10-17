using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// RSeprésente le document principal, qui contient la liste des versions.
    /// </summary>
    public class VersionManifest
    {
        [JsonPropertyName("versions")]
        public List<VersionManifestEntry> Versions { get; set; } = new();
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente une entrée de cette liste, avec son identifiant et son URL.
    /// </summary>
    public class VersionManifestEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("url")]
        public string Url { get; set; } = "";
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Classe responsable de la gestion du manifeste des versions de Minecraft.
    /// </summary>
    public class VersionManifestManager
    {
        private readonly GameDirectory _gameDirectory;

        /// <summary>
        /// Client HTTP utilisé pour effectuer les requêtes vers le manifeste des versions de Minecraft.
        /// </summary>
        private readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// URL du manifeste des versions de Minecraft.
        /// </summary>
        private const string ManifestUrl = "https://piston-meta.mojang.com/mc/game/version_manifest_v2.json";

        // --------------------------------------------------------------

        /// <summary>
        /// Initialise une nouvelle instance de la classe VersionManifestManager avec le répertoire du jeu spécifié.
        /// </summary>
        /// <param name="gameDirectory"></param>
        public VersionManifestManager(GameDirectory gameDirectory)
        {
            _gameDirectory = gameDirectory;
        }

        // --------------------------------------------------------------

        /// <summary>
        /// Recherche une version spécifique dans le manifeste des versions de Minecraft en utilisant son identifiant.
        /// </summary>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public async Task FindVersionAsync(string versionId)
        {
            string reponse = await _httpClient.GetStringAsync(ManifestUrl);

            VersionManifest? manifeste = JsonSerializer.Deserialize<VersionManifest>(reponse);

            // Vérifie si le manifeste a été correctement désérialisé
            if (manifeste == null)
            {
                Console.WriteLine("Impossible de lire le manifeste.");
                return;
            }

            VersionManifestEntry? version = manifeste.Versions.Find(v => v.Id == versionId);

            // Vérifie si la version a été trouvée.
            if (version == null)
            {
                Console.WriteLine($"Version {versionId} introuvable.");
                return;
            }

            Console.WriteLine($"Version trouvée : {version.Id}");
            Console.WriteLine($"URL des métadonnées : {version.Url}");
        }

        /// <summary>
        /// Télécharge les métadonnées d'une version spécifique de Minecraft en utilisant son identifiant.
        /// </summary>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public async Task DownloadVersionMetadataAsync(string versionId)
        {
            string reponse = await _httpClient.GetStringAsync(ManifestUrl);

            VersionManifest? manifeste = JsonSerializer.Deserialize<VersionManifest>(reponse);

            // Vérifie si le manifeste a été correctement désérialisé.
            if (manifeste == null)
            {
                Console.WriteLine("Impossible de lire le manifeste.");
                return;
            }

            VersionManifestEntry? version = manifeste.Versions.Find(v => v.Id == versionId);

            // Vérifie si la version a été trouvée.
            if (version == null)
            {
                Console.WriteLine($"Version {versionId} introuvable.");
                return;
            }

            string metadataJson = await _httpClient.GetStringAsync(version.Url);

            MinecraftVersionMetadata? metadata = JsonSerializer.Deserialize<MinecraftVersionMetadata>(metadataJson);

            // Vérifie si les métadonnées ont été correctement désérialisées.
            if (metadata == null)
            {
                Console.WriteLine("Impossible de lire les métadonnées.");
                return;
            }

            Console.WriteLine($"Version : {metadata.Id}");
            Console.WriteLine($"Classe principale : {metadata.MainClass}");

            if (metadata.JavaVersion != null)
            {
                Console.WriteLine($"Version majeure de Java requise : {metadata.JavaVersion.MajorVersion}");
            }

            Console.WriteLine($"Nombre de bibliothèques : {metadata.Libraries.Count}");
            Console.WriteLine();

            int limite = Math.Min(10, metadata.Libraries.Count);

            MinecraftLibrary? library = metadata.Libraries.Find(l => l.Name == "com.google.code.gson:gson:2.10.1");

            if (library?.Downloads?.Artifact == null)
            {
                Console.WriteLine("Bibliothèque ou fichier introuvable.");
                return;
            }

            MinecraftLibraryArtifact artifact = library.Downloads.Artifact;

            string destinationPath = Path.Combine(_gameDirectory.LibrariesPath,artifact.Path.Replace('/', Path.DirectorySeparatorChar));

            await DownloadFileAsync(artifact.Url, destinationPath);

            Console.WriteLine($"Chemin final : {destinationPath}");
        }

        /// <summary>
        /// Télécharge un fichier à partir d'une URL et le sauvegarde à une destination spécifiée.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="destinationPath"></param>
        /// <returns></returns>
        public async Task DownloadFileAsync(string url, string destinationPath)
        {
            string? directory = Path.GetDirectoryName(destinationPath);

            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            if (File.Exists(destinationPath))
            {
                Console.WriteLine($"Fichier déjà présent : {destinationPath}");
                return;
            }

            Console.WriteLine($"Téléchargement : {Path.GetFileName(destinationPath)}");

            byte[] contenu = await _httpClient.GetByteArrayAsync(url);

            await File.WriteAllBytesAsync(destinationPath, contenu);

            Console.WriteLine("Téléchargement terminé !");
        }

    }
}