
using System.Threading.Tasks;
using Microsoft.Identity.Client;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Gère l'authentification Microsoft des joueurs.
    /// </summary>
    public class MicrosoftAuthenticator
    {
        #region Champs privés
        private const string ClientId = "edffcf9b-984b-4bb2-bb26-62143fd0172a";
        private static readonly string[] Scopes = { "XboxLive.signin" };
        private readonly IPublicClientApplication _application;
        #endregion

        #region Méthodes publiques
        public MicrosoftAuthenticator()
        {
            _application = PublicClientApplicationBuilder
                .Create(ClientId)
                .WithAuthority("https://login.microsoftonline.com/consumers")
                .WithRedirectUri("http://localhost")
                .Build();
        }

        public async Task<AuthenticationResult> SignInAsync()
        {
            AuthenticationResult result = await _application
                .AcquireTokenInteractive(Scopes)
                .WithUseEmbeddedWebView(false)
                .ExecuteAsync();

            return result;
        }
        #endregion
    }
}