using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using LauncherMinecraftConsoleVersion.Game;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class AssetManager
    {
        #region Champs privés
        private readonly HttpClient _httpClient;
        private readonly GameDirectory _gameDirectory;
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
    }
}