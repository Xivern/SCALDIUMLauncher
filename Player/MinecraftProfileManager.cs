using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Gère la récupération du profil Minecraft du joueur.
    /// </summary>
    public class MinecraftProfileManager
    {
        #region Champs privés
        private const string ProfileUrl = "https://api.minecraftservices.com/minecraft/profile";    // URL de l'API pour récupérer le profil Minecraft
        private readonly HttpClient _httpClient;                                                    // Client HTTP pour effectuer les requêtes vers l'API
        #endregion

        #region Constructeur
        public MinecraftProfileManager()
        {
            _httpClient = new HttpClient();
        }
        #endregion

        #region Méthodes publiques
        public async Task<MinecraftProfileResponse> GetProfileAsync(string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new ArgumentException("Le jeton Minecraft est vide.", nameof(accessToken));
            }

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, ProfileUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            using HttpResponseMessage response = await _httpClient.SendAsync(request);
            string content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Échec de la récupération du profil Minecraft : {(int)response.StatusCode} - {content}");
            }

            MinecraftProfileResponse? profile = JsonSerializer.Deserialize<MinecraftProfileResponse>(content);

            return profile ?? throw new Exception("La réponse du profil Minecraft est vide ou invalide.");
        }
        #endregion
    }

    /// <summary>
    /// Représente les informations du profil Minecraft retournées par l'API.
    /// </summary>
    public class MinecraftProfileResponse
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}