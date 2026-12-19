
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Gère l'authentification auprès du service XSTS de Xbox.
    /// </summary>
    public class XstsAuthenticator
    {
        #region Champs privés
        private static readonly HttpClient HttpClient = new HttpClient();                       // Client HTTP pour effectuer les requêtes d'authentification
        private const string XstsAuthUrl = "https://xsts.auth.xboxlive.com/xsts/authorize";     // URL de l'API d'authentification XSTS
        #endregion

        #region Méthodes publiques
        /// <summary>
        /// Authentifie un utilisateur auprès du service XSTS de Xbox en utilisant un jeton Xbox Live.
        /// </summary>
        /// <param name="xboxLiveToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="HttpRequestException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<XstsAuthenticationResult> AuthenticateAsync(string xboxLiveToken)
        {
            if (string.IsNullOrWhiteSpace(xboxLiveToken))
            {
                throw new ArgumentException("Le jeton Xbox Live est vide.", nameof(xboxLiveToken));
            }

            // Prépare la requête d'authentification XSTS
            var request = new XstsAuthenticationRequest
            {
                Properties = new XstsAuthenticationProperties
                {
                    SandboxId = "RETAIL",
                    UserTokens = new List<string> { xboxLiveToken }
                },
                RelyingParty = "rp://api.minecraftservices.com/",
                TokenType = "JWT"
            };

            // Effectue la requête POST vers le service XSTS
            using HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, XstsAuthUrl);

            httpRequest.Headers.Add("Accept", "application/json");
            httpRequest.Headers.Add("x-xbl-contract-version", "1");
            httpRequest.Content = JsonContent.Create(request);

            using HttpResponseMessage response = await HttpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException($"Échec de l'authentification XSTS : {(int)response.StatusCode} - {error}");
            }

            // Lit la réponse JSON
            string responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Réponse XSTS reçue (contenu masqué).");
            XstsAuthenticationResponse? xstsResponse = JsonSerializer.Deserialize<XstsAuthenticationResponse>(responseContent);

            string? token = xstsResponse?.Token;
            string? userHash = xstsResponse?.DisplayClaims?.Xui?[0].UserHash;
            string? xuid = xstsResponse?.DisplayClaims?.Xui?[0].Xuid;

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(userHash))
            {
                throw new InvalidOperationException("La réponse XSTS ne contient pas les informations attendues.");
            }

            return new XstsAuthenticationResult(token, userHash, xuid);
        }

        /// <summary>
        /// Récupère le XUID (Xbox User ID) d'un utilisateur en utilisant un jeton Xbox Live et un UserHash attendu.
        /// </summary>
        /// <param name="xboxLiveToken"></param>
        /// <param name="expectedUserHash"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<string?> GetXuidAsync(string xboxLiveToken, string expectedUserHash)
        {
            if (string.IsNullOrWhiteSpace(xboxLiveToken))
                throw new ArgumentException("Le jeton Xbox Live est vide.", nameof(xboxLiveToken));

            var request = new XstsAuthenticationRequest
            {
                Properties = new XstsAuthenticationProperties
                {
                    SandboxId = "RETAIL",
                    UserTokens = new List<string> { xboxLiveToken }
                },
                RelyingParty = "http://xboxlive.com",
                TokenType = "JWT"
            };

            using HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, XstsAuthUrl);
            httpRequest.Headers.Add("Accept", "application/json");
            httpRequest.Headers.Add("x-xbl-contract-version", "1");
            httpRequest.Content = JsonContent.Create(request);

            using HttpResponseMessage response = await HttpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Impossible de récupérer le XUID (HTTP {(int)response.StatusCode}).");
                return null;
            }

            XstsAuthenticationResponse? xstsResponse = await response.Content.ReadFromJsonAsync<XstsAuthenticationResponse>();

            XstsUserClaim? userClaim = xstsResponse?.DisplayClaims?.Xui?[0];

            if (userClaim == null || userClaim.UserHash != expectedUserHash)
            {
                Console.WriteLine("Les informations Xbox reçues ne correspondent pas au compte connecté.");
                return null;
            }

            return userClaim.Xuid;
        }
        #endregion
    }

    /// <summary>
    /// Contient les informations retournées par XSTS.
    /// </summary>
    public class XstsAuthenticationResult
    {
        #region Propriétés publiques

        public string Token { get; }
        public string UserHash { get; }
        public string? Xuid { get; }

        #endregion

        #region Constructeur

        public XstsAuthenticationResult(string token, string userHash, string? xuid)
        {
            Token = token;
            UserHash = userHash;
            Xuid = xuid;
        }

        #endregion
    }

    // Classes internes pour la sérialisation/désérialisation JSON des requêtes et réponses XSTS
    internal class XstsAuthenticationRequest
    {
        [JsonPropertyName("Properties")]                                            // Propriétés de la requête d'authentification XSTS
        public XstsAuthenticationProperties Properties { get; set; } = new();

        [JsonPropertyName("RelyingParty")]                                          // URL de la partie de confiance pour l'authentification XSTS
        public string RelyingParty { get; set; } = "";

        [JsonPropertyName("TokenType")]                                             // Type de jeton demandé pour l'authentification XSTS
        public string TokenType { get; set; } = "";
    }

    // Classes internes pour la sérialisation/désérialisation JSON des réponses XSTS
    internal class XstsAuthenticationProperties
    {
        [JsonPropertyName("SandboxId")]                                             // Identifiant du bac à sable pour l'authentification XSTS
        public string SandboxId { get; set; } = "";

        [JsonPropertyName("UserTokens")]                                            // Liste des jetons d'utilisateur pour l'authentification XSTS
        public List<string> UserTokens { get; set; } = new();
    }

    // Classes internes pour la sérialisation/désérialisation JSON des réponses XSTS
    internal class XstsAuthenticationResponse
    {
        [JsonPropertyName("Token")]                                                 // Jeton d'authentification XSTS renvoyé par l'API
        public string? Token { get; set; }

        [JsonPropertyName("DisplayClaims")]                                         // Informations sur les revendications d'affichage associées à l'utilisateur XSTS
        public XstsDisplayClaims? DisplayClaims { get; set; }
    }

    // Classes internes pour la sérialisation/désérialisation JSON des revendications d'affichage XSTS
    internal class XstsDisplayClaims
    {
        [JsonPropertyName("xui")]                                                   // Liste des revendications d'utilisateur XSTS (XUI) associées à l'utilisateur
        public List<XstsUserClaim>? Xui { get; set; }
    }

    // Classes internes pour la sérialisation/désérialisation JSON des revendications d'utilisateur XSTS
    internal class XstsUserClaim
    {
        [JsonPropertyName("uhs")]
        public string? UserHash { get; set; }

        [JsonPropertyName("xid")]
        public string? Xuid { get; set; }
    }
}