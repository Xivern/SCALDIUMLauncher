using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Security.Cryptography;

using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    #region Classes publiques
    /// <summary>
    /// RSeprésente le document principal, qui contient la liste des versions.
    /// </summary>
    public class VersionManifest
    {
        [JsonPropertyName("versions")]
        public List<VersionManifestEntry> Versions { get; set; } = new();
    }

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
    #endregion

    /// <summary>
    /// Classe responsable de la gestion du manifeste des versions de Minecraft.
    /// </summary>
    public class VersionManifestManager
    {
        #region Champs privés
        private readonly GameDirectory _gameDirectory;
        private readonly HttpClient _httpClient = new HttpClient();         // Client HTTP utilisé pour effectuer les requêtes vers le manifeste des versions de Minecraft.
        private const string ManifestUrl = "https://piston-meta.mojang.com/mc/game/version_manifest_v2.json";   //URL du manifeste des versions de Minecraft.
        #endregion

        #region Constructeur
        /// <summary>
        /// Initialise une nouvelle instance de la classe VersionManifestManager avec le répertoire du jeu spécifié.
        /// </summary>
        /// <param name="gameDirectory"></param>
        public VersionManifestManager(GameDirectory gameDirectory)
        {
            _gameDirectory = gameDirectory;
        }
        #endregion

        #region Méthodes publiques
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
        /// Télécharge un fichier à partir d'une URL et le sauvegarde à une destination spécifiée.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="destinationPath"></param>
        /// <returns></returns>
        public async Task<bool> DownloadFileAsync(string url, string destinationPath, string? expectedSha1 = null)
        {
            string? directory = Path.GetDirectoryName(destinationPath);

            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            // Vérifier si le fichier existe déjà.
            if (File.Exists(destinationPath))
            {
                if (string.IsNullOrWhiteSpace(expectedSha1))
                {
                    Console.WriteLine($"Fichier déjà présent, empreinte indisponible : {destinationPath}");
                    return false;
                }

                if (await FileMatchesSha1Async(destinationPath, expectedSha1))
                {
                    Console.WriteLine($"Fichier déjà présent et valide : {destinationPath}");
                    return true;
                }

                Console.WriteLine("Le fichier existant est invalide. Nouveau téléchargement nécessaire.");
            }

            // Télécharger le contenu en mémoire.
            Console.WriteLine($"Téléchargement : {Path.GetFileName(destinationPath)}");

            byte[] contenu = await _httpClient.GetByteArrayAsync(url);

            // Vérifier l'empreinte du téléchargement, si elle est disponible.
            if (!string.IsNullOrWhiteSpace(expectedSha1))
            {
                string actualSha1 = Convert.ToHexString(SHA1.HashData(contenu)).ToLowerInvariant();

                if (!string.Equals(actualSha1, expectedSha1, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Erreur : l'empreinte SHA-1 ne correspond pas.");
                    Console.WriteLine($"Empreinte attendue : {expectedSha1}");
                    Console.WriteLine($"Empreinte obtenue : {actualSha1}");
                    return false;
                }

                Console.WriteLine("Vérification SHA-1 réussie !");
            }
            else
            {
                Console.WriteLine("Attention : aucune empreinte SHA-1 disponible pour ce fichier.");
            }

            // Enregistrer le fichier seulement après la vérification.
            string temporaryPath = destinationPath + ".download";

            await File.WriteAllBytesAsync(temporaryPath, contenu);

            // Remplacer l'ancien fichier seulement si le nouveau est prêt.
            File.Move(temporaryPath, destinationPath, true);

            Console.WriteLine("Téléchargement terminé !");
            return true;
        }

        /// <summary>
        /// Vérifie si le fichier spécifié correspond à l'empreinte SHA-1 attendue.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="expectedSha1"></param>
        /// <returns></returns>
        private async Task<bool> FileMatchesSha1Async(string filePath, string expectedSha1)
        {
            byte[] contenu = await File.ReadAllBytesAsync(filePath);

            string actualSha1 = Convert.ToHexString(SHA1.HashData(contenu)).ToLowerInvariant();

            return string.Equals(actualSha1, expectedSha1, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Télécharge le fichier client Minecraft pour une version spécifique en utilisant les métadonnées fournies.
        /// </summary>
        /// <param name="metadata"></param>
        /// <returns></returns>
        public async Task<bool> DownloadClientAsync(MinecraftVersionMetadata metadata)
        {
            MinecraftClientDownload? client = metadata.Downloads?.Client;

            // Vérifie si le téléchargement du client est disponible.
            if (client == null || string.IsNullOrWhiteSpace(client.Url))
            {
                Console.WriteLine("Téléchargement du client introuvable.");
                return false;
            }

            string destinationPath = _gameDirectory.GetVersionClientPath(metadata.Id);
            bool success = await DownloadFileAsync(client.Url, destinationPath, client.Sha1);

            // Le téléchargement du client a échoué.
            if (!success)
            {
                Console.WriteLine("Échec du téléchargement du client Minecraft.");
                return false;
            }

            Console.WriteLine("Client Minecraft prêt !");
            return true;
        }

        /// <summary>
        /// Télécharge les métadonnées d'une version spécifique de Minecraft en utilisant son identifiant.
        /// </summary>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public async Task<MinecraftVersionMetadata?> DownloadVersionMetadataAsync(string versionId)
        {
            // Etape 1 : Récupérer le manifeste des versions. -------------------------------------------------------------
            string reponse = await _httpClient.GetStringAsync(ManifestUrl);
            VersionManifest? manifeste = JsonSerializer.Deserialize<VersionManifest>(reponse);

            // Etape 2 : Rechercher la version spécifique dans le manifeste. ----------------------------------------------
            if (manifeste == null)
            {
                Console.WriteLine("Impossible de lire le manifeste.");
                return null;
            }
            VersionManifestEntry? version = manifeste.Versions.Find(v => v.Id == versionId);

            // Etape 3 : Télécharger les métadonnées de la version. -------------------------------------------------------
            if (version == null)
            {
                Console.WriteLine($"Version {versionId} introuvable.");
                return null;
            }
            string metadataJson = await _httpClient.GetStringAsync(version.Url);

            // Etape 4 : Désérialiser les métadonnées et afficher les informations. ---------------------------------------
            MinecraftVersionMetadata? metadata = JsonSerializer.Deserialize<MinecraftVersionMetadata>(metadataJson);

            // // Etape 5 : Vérifie si les métadonnées ont été correctement désérialisées. --------------------------------
            if (metadata == null)
            {
                Console.WriteLine("Impossible de lire les métadonnées.");
                return null;
            }

            // Vérifier si les métadonnées utilisent l'identifiant Xbox XUID.
            bool xuidRequired = metadataJson.Contains("${auth_xuid}", StringComparison.Ordinal);

            Console.WriteLine(xuidRequired
                ? "La variable ${auth_xuid} est présente dans les métadonnées."
                : "La variable ${auth_xuid} est absente des métadonnées.");

            Console.WriteLine($"Version : {metadata.Id}");
            Console.WriteLine($"Classe principale : {metadata.MainClass}");
            Console.WriteLine();
            Console.WriteLine($"Identifiant des ressources : {metadata.Assets}");
            Console.WriteLine($"URL de l'index : {metadata.AssetIndex?.Url}");

            // Etape 6 : Télécharge le fichier client Minecraft pour cette version. ---------------------------------------
            bool clientPret = await DownloadClientAsync(metadata);
            if (!clientPret)
            {
                return null;
            }

            // Etape 7 : Vérifie si la version de Java est spécifiée dans les métadonnées. --------------------------------
            if (metadata.JavaVersion != null)
            {
                Console.WriteLine($"Version majeure de Java requise : {metadata.JavaVersion.MajorVersion}");
            }
            Console.WriteLine($"Nombre de bibliothèques : {metadata.Libraries.Count}");
            Console.WriteLine();

            // Etape 8 : Télécharge les bibliothèques en respectant les règles. -------------------------------------------
            LibraryRuleEvaluator ruleEvaluator = new LibraryRuleEvaluator();
            int incompatibles = 0;
            int total = metadata.Libraries.Count;
            int telechargeables = 0;
            int ignores = 0;

            Console.WriteLine("Préparation du téléchargement des bibliothèques...");
            Console.WriteLine();

            for (int i = 0; i < total; i++)
            {
                MinecraftLibrary library = metadata.Libraries[i];

                // Vérifier les règles pour la bibliothèque actuelle.
                if (!ruleEvaluator.IsAllowed(library))
                {
                    incompatibles++;
                    Console.WriteLine($"Bibliothèque ignorée (règles incompatibles) : {library.Name}");
                    continue;
                }

                // Vérifier la compatibilité de l'architecture pour la bibliothèque actuelle.
                if (!ruleEvaluator.IsArchitectureCompatible(library))
                {
                    incompatibles++;
                    Console.WriteLine($"Bibliothèque ignorée (architecture incompatible) : {library.Name}");
                    continue;
                }

                // Vérifier que les métadonnées fournissent un artefact téléchargeable.
                MinecraftLibraryArtifact? artifact = library.Downloads?.Artifact;

                if (artifact == null || string.IsNullOrWhiteSpace(artifact.Path) || string.IsNullOrWhiteSpace(artifact.Url))
                {
                    ignores++;
                    continue;
                }

                string destinationPath = Path.Combine(_gameDirectory.LibrariesPath, artifact.Path.Replace('/', Path.DirectorySeparatorChar));

                Console.WriteLine($"Bibliothèque {i + 1}/{total} : {library.Name}");

                bool success = await DownloadFileAsync(artifact.Url, destinationPath, artifact.Sha1);

                if (!success)
                {
                    Console.WriteLine($"Échec du téléchargement de la bibliothèque : {library.Name}");
                    return null;
                }
                telechargeables++;
            }

            Console.WriteLine();
            Console.WriteLine("Traitement des bibliothèques terminé :");
            Console.WriteLine($">> Entrées dans les métadonnées : {total}");
            Console.WriteLine($">> Artefacts traités : {telechargeables}");
            Console.WriteLine($">> Bibliothèques exclues par les règles : {incompatibles}");
            Console.WriteLine($">> Entrées ignorées : {ignores}");

            // Étape 9 : Construire le classpath complet pour cette version de Minecraft.
            Console.WriteLine();
            Console.WriteLine("Construction du classpath...");

            ClasspathBuilder builder = new ClasspathBuilder(_gameDirectory);
            NativeLibraryExtractor nativeExtractor = new NativeLibraryExtractor(_gameDirectory);

            // Étape 10 : Extraire les natives pour Windows si elles sont présentes.
            nativeExtractor.ExtractWindowsNatives(metadata);

            // Étape 11 : Construire le classpath complet pour cette version de Minecraft.
            List<string> classpath = builder.BuildClasspath(metadata);

            Console.WriteLine();
            Console.WriteLine($"Nombre d'entrées dans le classpath : {classpath.Count}");

            foreach (string path in classpath)
            {
                Console.WriteLine(path);
            }

            return metadata;
        }
        #endregion 
    }
}