
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Linq;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Gère l'authentification auprès de Xbox Live.
    /// </summary>
    public class XboxAuthenticator
    {
        #region Champs publiques
        private static readonly HttpClient HttpClient = new HttpClient();                               // Client HTTP pour effectuer les requêtes d'authentification
        private const string XboxAuthUrl = "https://user.auth.xboxlive.com/user/authenticate";          // URL de l'API d'authentification Xbox Live
        #endregion

        #region Méthodes publiques
        public async Task<XboxAuthenticationResult> AuthenticateAsync(string microsoftAccessToken)
        {
            if (string.IsNullOrWhiteSpace(microsoftAccessToken))
            {
                throw new ArgumentException("Le jeton Microsoft est vide.", nameof(microsoftAccessToken));
            }

            // Prépare la requête d'authentification Xbox Live avec le jeton d'accès Microsoft fourni
            var request = new XboxAuthenticationRequest
            {
                Properties = new XboxAuthenticationProperties
                {
                    AuthMethod = "RPS",
                    SiteName = "user.auth.xboxlive.com",
                    RpsTicket = "d=" + microsoftAccessToken
                },
                RelyingParty = "http://auth.xboxlive.com",
                TokenType = "JWT"
            };

            // Effectue la requête POST vers l'API d'authentification Xbox Live
            using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(XboxAuthUrl, request);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Échec de l'authentification Xbox Live : {(int)response.StatusCode} - {error}");
            }

            // Lit la réponse JSON et extrait le jeton d'authentification et le hash utilisateur
            XboxAuthenticationResponse? xboxResponse = await response.Content.ReadFromJsonAsync<XboxAuthenticationResponse>();

            string? token = xboxResponse?.Token;
            XboxUserClaim? userClaim = xboxResponse?.DisplayClaims?.Xui?.FirstOrDefault();
            string? userHash = userClaim?.UserHash;
            string? xuid = userClaim?.Xuid;

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(userHash))
            {
                throw new InvalidOperationException("La réponse Xbox Live ne contient pas les informations attendues.");
            }

            return new XboxAuthenticationResult(token, userHash, xuid);
        }
        #endregion
    }

    public class XboxAuthenticationResult
    {
        #region Champs publiques
        public string Token { get; }
        public string UserHash { get; }
        public string? Xuid { get; }
        #endregion

        #region Constructeur
        public XboxAuthenticationResult(string token, string userHash, string? xuid)
        {
            Token = token;
            UserHash = userHash;
            Xuid = xuid;
        }
        #endregion
    }

    // Classes internes pour la sérialisation/désérialisation JSON des requêtes et réponses Xbox Live
    internal class XboxAuthenticationRequest
    {
        [JsonPropertyName("Properties")]            // Propriétés de la requête d'authentification Xbox Live
        public XboxAuthenticationProperties Properties { get; set; } = new();

        [JsonPropertyName("RelyingParty")]          // URL de la partie de confiance pour l'authentification Xbox Live
        public string RelyingParty { get; set; } = "";

        [JsonPropertyName("TokenType")]             // Type de jeton demandé pour l'authentification Xbox Live
        public string TokenType { get; set; } = "";
    }

    // Classes internes pour la sérialisation/désérialisation JSON des réponses Xbox Live
    internal class XboxAuthenticationProperties
    {
        [JsonPropertyName("AuthMethod")]            // Méthode d'authentification utilisée pour la requête Xbox Live
        public string AuthMethod { get; set; } = "";

        [JsonPropertyName("SiteName")]              // Nom du site pour l'authentification Xbox Live
        public string SiteName { get; set; } = "";

        [JsonPropertyName("RpsTicket")]             // Jeton RPS (Request for Public Service) utilisé pour l'authentification Xbox Live
        public string RpsTicket { get; set; } = "";
    }

    // Classes internes pour la sérialisation/désérialisation JSON des réponses Xbox Live
    internal class XboxAuthenticationResponse
    {
        [JsonPropertyName("Token")]                 // Jeton d'authentification Xbox Live renvoyé par l'API
        public string? Token { get; set; }

        [JsonPropertyName("DisplayClaims")]         // Informations sur les revendications d'affichage associées à l'utilisateur Xbox Live
        public XboxDisplayClaims? DisplayClaims { get; set; }
    }

    // / Classes internes pour la sérialisation/désérialisation JSON des revendications d'affichage Xbox Live
    internal class XboxDisplayClaims
    {
        [JsonPropertyName("xui")]                   // Liste des revendications d'utilisateur Xbox Live (XUI) associées à l'utilisateur
        public List<XboxUserClaim>? Xui { get; set; }
    }

    // Classes internes pour la sérialisation/désérialisation JSON des revendications d'utilisateur Xbox Live
    internal class XboxUserClaim
    {
        [JsonPropertyName("uhs")]
        public string? UserHash { get; set; }

        [JsonPropertyName("xid")]
        public string? Xuid { get; set; }
    }
}