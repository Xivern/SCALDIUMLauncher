using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using LauncherMinecraftConsoleVersion.Game;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Generic;
using System.Threading;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class AssetManager
    {
        #region Champs privés
        private readonly HttpClient _httpClient;
        private readonly GameDirectory _gameDirectory;
        private const string AssetBaseUrl = "https://resources.download.minecraft.net/";
        #endregion

        #region Constructeur
        public AssetManager(GameDirectory gameDirectory)
        {
            _httpClient = new HttpClient();
            _gameDirectory = gameDirectory;
        }
        #endregion

        #region Méthodes publiques
        /// <summary>
        /// Télécharge l'index des ressources pour une version spécifique de Minecraft.
        /// </summary>
        /// <param name="metadata"></param>
        /// <returns></returns>
        public async Task<AssetIndexMetadata?> DownloadAssetIndexAsync(MinecraftVersionMetadata metadata)
        {
            // Vérifier que les informations de l'index existent.
            if (metadata.AssetIndex == null || string.IsNullOrWhiteSpace(metadata.AssetIndex.Url))
            {
                Console.WriteLine("Informations de l'index des ressources introuvables.");
                return null;
            }

            try
            {
                Console.WriteLine("Téléchargement de l'index des ressources...");

                // Télécharger le contenu JSON depuis Mojang.
                string json = await _httpClient.GetStringAsync(metadata.AssetIndex.Url);

                // Convertir le JSON en objets C#.
                AssetIndexMetadata? assetIndex = JsonSerializer.Deserialize<AssetIndexMetadata>(json);

                if (assetIndex == null)
                {
                    Console.WriteLine("Impossible de lire l'index des ressources.");
                    return null;
                }

                // Construire le chemin du fichier JSON.
                string indexPath = Path.Combine(_gameDirectory.AssetsIndexesPath, $"{metadata.AssetIndex.Id}.json");

                // Enregistrer le JSON sur le disque.
                await File.WriteAllTextAsync(indexPath, json);
                Console.WriteLine($"Index enregistré : {indexPath}");

                Console.WriteLine($"Index récupéré : {assetIndex.Objects.Count} ressources.");
                return assetIndex;
            }
            catch (HttpRequestException exception)
            {
                Console.WriteLine($"Erreur réseau : {exception.Message}");
                return null;
            }
            catch (JsonException exception)
            {
                Console.WriteLine($"Erreur lors de la lecture du JSON : {exception.Message}");
                return null;
            }
        }
        #endregion

        #region Méthodes privées
        /// <summary>
        /// Construit le chemin complet d'un objet de ressource à partir de son hash.
        /// </summary>
        /// <param name="hash"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string GetAssetObjectPath(string hash)
        {
            if (string.IsNullOrWhiteSpace(hash) || hash.Length < 2)
            {
                throw new ArgumentException(
                    "Le hash de la ressource est invalide.",
                    nameof(hash));
            }

            string prefix = hash[..2];

            return Path.Combine(
                _gameDirectory.AssetsObjectsPath,
                prefix,
                hash);
        }

        /// <summary>
        /// Vérifie si un fichier existe et si son hash correspond à celui attendu.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="expectedHash"></param>
        /// <returns></returns>
        private async Task<bool> IsFileValidAsync(string filePath, string expectedHash)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            await using FileStream stream = File.OpenRead(filePath);

            byte[] hashBytes = await SHA1.HashDataAsync(stream);

            string actualHash = Convert.ToHexString(hashBytes).ToLowerInvariant();

            return actualHash == expectedHash;
        }

        /// <summary>
        /// Télécharge un objet de ressource à partir de son hash et de ses métadonnées.
        /// </summary>
        /// <param name="hash"></param>
        /// <param name="assetObject"></param>
        /// <returns></returns>
        private async Task<bool> DownloadAssetAsync(string hash, AssetObject assetObject)
        {
            try
            {
                // Vérification du hash
                if (string.IsNullOrWhiteSpace(hash) || hash.Length != 40)
                {
                    return false;
                }
                string filePath = GetAssetObjectPath(hash);

                // Si le fichier existe déjà et est valide, inutile de le télécharger
                if (await IsFileValidAsync(filePath, hash))
                {
                    return true;
                }

                // Création du dossier de destination
                string? directory = Path.GetDirectoryName(filePath);

                if (directory == null)
                {
                    return false;
                }
                Directory.CreateDirectory(directory);

                // Construction de l'URL de téléchargement
                string prefix = hash[..2];
                string url = $"{AssetBaseUrl}{prefix}/{hash}";

                // Téléchargement de la ressource
                byte[] fileBytes = await _httpClient.GetByteArrayAsync(url);

                // Vérification de la taille
                if (fileBytes.LongLength != assetObject.Size)
                {
                    return false;
                }

                // Vérification du hash SHA-1
                byte[] hashBytes = SHA1.HashData(fileBytes);
                string actualHash = Convert.ToHexString(hashBytes).ToLowerInvariant();

                if (actualHash != hash)
                {
                    return false;
                }

                // Enregistrement temporaire puis déplacement
                string temporaryPath = filePath + ".tmp";

                await File.WriteAllBytesAsync(temporaryPath, fileBytes);

                File.Move(temporaryPath, filePath, true);

                return true;
            }
            catch (HttpRequestException exception)
            {
                Console.WriteLine(
                    $"\nErreur réseau pour la ressource {hash} : {exception.Message}");

                return false;
            }
            catch (IOException exception)
            {
                Console.WriteLine(
                    $"\nErreur d'écriture pour la ressource {hash} : {exception.Message}");

                return false;
            }
        }

        /// <summary>
        /// Affiche la progression du téléchargement des ressources dans la console.
        /// </summary>
        /// <param name="processed"></param>
        /// <param name="total"></param>
        /// <param name="downloaded"></param>
        /// <param name="skipped"></param>
        /// <param name="errors"></param>
        private void DisplayProgress(int processed, int total, int downloaded, int skipped, int errors)
        {
            const int barLength = 30;                                   // Longueur de la barre de progression
            double percentage = (double)processed / total * 100;        // Pourcentage de progression
            int filledLength = (int)(percentage / 100 * barLength);     // Longueur de la partie remplie de la barre de progression

            string progressBar = new string('█', filledLength) + new string('░', barLength - filledLength);

            string progress = $"[{progressBar}] {percentage,6:F2}% " + $"({processed}/{total})";

            string statistics = $"Téléchargées : {downloaded} | " + $"Déjà présentes : {skipped} | " + $"Erreurs : {errors}";

            Console.Write($"\r{progress}  {statistics}");

            if (processed == total)
            {
                Console.WriteLine();
            }
        }
        #endregion

        #region Méthode principale
        /// <summary>
        /// Télécharge toutes les ressources listées dans l'index des ressources.
        /// </summary>
        /// <param name="assetIndex"></param>
        /// <returns></returns>
        public async Task DownloadAllAssetsAsync(AssetIndexMetadata assetIndex)
        {
            int total = assetIndex.Objects.Count;

            if (total == 0)
            {
                Console.WriteLine("Aucune ressource à télécharger.");
                return;
            }

            // --------------------------- DEBUT ---------------------------

            int processed = 0;
            int downloaded = 0;
            int skipped = 0;
            int errors = 0;

            //Nombre maximum de téléchargements simultanés
            const int maxConcurrentDownloads = 8;
            using SemaphoreSlim semaphore = new SemaphoreSlim(maxConcurrentDownloads);      

            object consoleLock = new object();

            Console.WriteLine();
            Console.WriteLine("Téléchargement des ressources Minecraft...");

            List<Task> tasks = new List<Task>();

            foreach (KeyValuePair<string, AssetObject> asset in assetIndex.Objects)
            {
                await semaphore.WaitAsync();

                // ------------------------ Téléchargement ------------------------

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        string hash = asset.Value.Hash;
                        bool alreadyExists = await IsFileValidAsync(GetAssetObjectPath(hash),hash);
                        bool success = await DownloadAssetAsync(hash,asset.Value);

                        // Mise à jour des compteurs et affichage de la progression
                        lock (consoleLock)
                        {
                            if (!success)
                            {
                                errors++;
                            }
                            else if (alreadyExists)
                            {
                                skipped++;
                            }
                            else
                            {
                                downloaded++;
                            }

                            processed++;

                            DisplayProgress(processed, total, downloaded, skipped, errors);
                        }
                    }
                    catch (Exception exception)
                    {
                        lock (consoleLock)
                        {
                            errors++;
                            processed++;

                            Console.WriteLine($"\nErreur : {exception.Message}");

                            DisplayProgress(processed, total, downloaded, skipped, errors);
                        }
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);

            // --------------------------- FIN ---------------------------

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Téléchargement des ressources terminé !");
            Console.WriteLine($"Ressources téléchargées : {downloaded}");
            Console.WriteLine($"Ressources déjà présentes : {skipped}");
            Console.WriteLine($"Erreurs : {errors}");
        }
        #endregion
    }
}