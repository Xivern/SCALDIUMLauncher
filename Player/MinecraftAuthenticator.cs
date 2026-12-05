
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Gère l'authentification auprès des services Minecraft.
    /// </summary>
    public class MinecraftAuthenticator
    {
        #region Champs privés
        private static readonly HttpClient HttpClient = new HttpClient();                                               // Client HTTP pour effectuer les requêtes d'authentification
        private const string MinecraftAuthUrl = "https://api.minecraftservices.com/authentication/login_with_xbox";     // URL de l'API d'authentification Minecraft
        #endregion

        #region Méthodes publiques
        public async Task<MinecraftAuthenticationResult> AuthenticateAsync(string xstsToken, string userHash)
        {
            if (string.IsNullOrWhiteSpace(xstsToken))
            {
                throw new ArgumentException("Le jeton XSTS est vide.", nameof(xstsToken));
            }

            if (string.IsNullOrWhiteSpace(userHash))
            {
                throw new ArgumentException("Le UserHash est vide.", nameof(userHash));
            }

            // Construit le jeton d'identité attendu par Minecraft
            string identityToken = $"XBL3.0 x={userHash};{xstsToken}";

            var request = new MinecraftAuthenticationRequest
            {
                IdentityToken = identityToken
            };

            // Envoie la requête d'authentification à Minecraft Services
            using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(MinecraftAuthUrl, request);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException($"Échec de l'authentification Minecraft : {(int)response.StatusCode} - {error}");
            }

            MinecraftAuthenticationResponse? minecraftResponse = await response.Content.ReadFromJsonAsync<MinecraftAuthenticationResponse>();

            string? accessToken = minecraftResponse?.AccessToken;

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new InvalidOperationException("La réponse Minecraft ne contient pas de jeton d'accès.");
            }

            return new MinecraftAuthenticationResult(accessToken, minecraftResponse!.ExpiresIn);
        }
        #endregion
    }

    /// <summary>
    /// Contient les informations retournées par Minecraft Services.
    /// </summary>
    public class MinecraftAuthenticationResult
    {
        #region Propriétés publiques
        public string AccessToken { get; }              // Jeton d'accès Minecraft renvoyé par l'API
        public int ExpiresIn { get; }                   // Durée de validité du jeton d'accès en secondes
        #endregion

        #region Constructeur
        public MinecraftAuthenticationResult(string accessToken, int expiresIn)
        {
            AccessToken = accessToken;                  // Initialise le jeton d'accès Minecraft
            ExpiresIn = expiresIn;                      // Initialise la durée de validité du jeton d'accès en secondes
        }
        #endregion
    }

    // Classes internes pour la sérialisation/désérialisation JSON des requêtes et réponses Minecraft
    internal class MinecraftAuthenticationRequest
    {
        [JsonPropertyName("identityToken")]             // Jeton d'identité utilisé pour l'authentification auprès de Minecraft Services
        public string IdentityToken { get; set; } = "";
    }

    // Classes internes pour la sérialisation/désérialisation JSON des réponses Minecraft
    internal class MinecraftAuthenticationResponse
    {
        [JsonPropertyName("access_token")]              // Jeton d'accès renvoyé par l'API Minecraft Services
        public string? AccessToken { get; set; }

        [JsonPropertyName("expires_in")]                // Durée de validité du jeton d'accès en secondes renvoyée par l'API Minecraft Services
        public int ExpiresIn { get; set; }
    }
}