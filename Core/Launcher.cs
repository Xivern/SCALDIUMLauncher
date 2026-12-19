using LauncherMinecraftConsoleVersion.Game;
using LauncherMinecraftConsoleVersion.Java;
using LauncherMinecraftConsoleVersion.Minecraft;
using LauncherMinecraftConsoleVersion.Player;
using Microsoft.Identity.Client;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace LauncherMinecraftConsoleVersion.Core
{
    /// <summary>
    /// Représente le launcher de Minecraft et gère l'affichage du menu et les interactions avec l'utilisateur.
    /// </summary>
    public class Launcher
    {
        #region Champs Privés
        private bool _launcherOuvert = true;            // Indique si le launcher est ouvert et en cours d'exécution

        private readonly VersionManager _versionManager;                    // Instance de VersionManager pour gérer les versions de Minecraft
        private readonly JavaManager _javaManager;                          // Instance de JavaManager pour gérer Java
        private readonly GameDirectory _gameDirectory;                      // Instance de GameDirectory pour gérer le répertoire du jeu
        private readonly VersionManifestManager _versionManifestManager;    // Instance de VersionManifestManager pour gérer les métadonnées des versions
        private PlayerProfile? _playerProfile;                              // Instance de PlayerProfile pour stocker les informations du joueur

        #endregion

        #region Constructeurs
        public Launcher()
        {
            _versionManager = new VersionManager();
            _javaManager = new JavaManager();
            _gameDirectory = new GameDirectory();
            _versionManifestManager = new VersionManifestManager(_gameDirectory);
        }
        #endregion

        #region Methodes Privées
        /// <summary>
        /// Affiche le menu principal du launcher dans la console.
        /// </summary>
        private void AfficherMenu()
        {
            Console.WriteLine("===============================");
            Console.WriteLine("       SCALDIUM Launcher       ");
            Console.WriteLine("===============================");
            Console.WriteLine();

            AfficherVersionSelectionnee();

            Console.WriteLine();

            Console.WriteLine("1. Afficher les versions");
            Console.WriteLine("2. Choisir une version");
            Console.WriteLine("3. Lancer Minecraft");
            Console.WriteLine("4. Tester la connexion Microsoft");
            Console.WriteLine("5. Quitter");

            Console.WriteLine();
            Console.Write("Votre choix : ");
        }

        /// <summary>
        /// Lit le choix de l'utilisateur depuis la console.
        /// </summary>
        /// <returns>Le choix de l'utilisateur.</returns>
        private string? LireChoix()
        {
            return Console.ReadLine();
        }

        /// <summary>
        /// Traite le choix de l'utilisateur et effectue l'action correspondante.
        /// </summary>
        /// <param name="choix">Le choix de l'utilisateur.</param>
        private async Task TraiterChoixAsync(string? choix)
        {
            switch (choix)
            {
                case "1":
                    AfficherVersions();
                    break;

                case "2":
                    ChoisirVersion();
                    break;

                case "3":
                    await LancerMinecraftAsync();
                    break;

                case "4":
                    await TesterConnexionMicrosoftAsync();
                    break;

                case "5":
                    _launcherOuvert = false;
                    Console.WriteLine("Fermeture du launcher...");
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }

        /// <summary>
        /// Teste la connexion Microsoft et les étapes d'authentification Xbox Live, XSTS et Minecraft Services.
        /// </summary>
        private async Task TesterConnexionMicrosoftAsync()
        {
            Console.WriteLine("Connexion à Microsoft...");
            Console.WriteLine();

            MicrosoftAuthenticator authenticator = new MicrosoftAuthenticator();

            try
            {
                // ÉTAPE 1 : Microsoft
                AuthenticationResult result = await authenticator.SignInAsync();
                Console.WriteLine("Authentification Microsoft réussie !");
                Console.WriteLine($"Compte : {result.Account.Username}");

                // ÉTAPE 2 : Xbox Live
                Console.WriteLine();
                Console.WriteLine("Authentification auprès de Xbox Live...");
                XboxAuthenticator xboxAuthenticator = new XboxAuthenticator();
                XboxAuthenticationResult xboxResult = await xboxAuthenticator.AuthenticateAsync(result.AccessToken);
                Console.WriteLine("Authentification Xbox Live réussie !");

                // ÉTAPE 3 : XSTS
                Console.WriteLine();
                Console.WriteLine("Authentification auprès de XSTS...");
                XstsAuthenticator xstsAuthenticator = new XstsAuthenticator();
                XstsAuthenticationResult xstsResult = await xstsAuthenticator.AuthenticateAsync(xboxResult.Token);
                Console.WriteLine("Authentification XSTS réussie !");

                // ÉTAPE 3 Bis : Récupération du XUID avec une seconde requête XSTS
                string? xuid = await xstsAuthenticator.GetXuidAsync(xboxResult.Token, xboxResult.UserHash);

                // ÉTAPE 4 : Minecraft Services
                Console.WriteLine();
                Console.WriteLine("Authentification auprès de Minecraft Services...");
                MinecraftAuthenticator minecraftAuthenticator = new MinecraftAuthenticator();
                MinecraftAuthenticationResult minecraftResult = await minecraftAuthenticator.AuthenticateAsync(xstsResult.Token, xstsResult.UserHash);
                Console.WriteLine("Authentification Minecraft réussie !");
                Console.WriteLine($"Durée de validité du jeton : {minecraftResult.ExpiresIn} secondes");

                Console.WriteLine("\nLes quatre étapes d'authentification ont réussi !");

                // Récupération du profil Minecraft
                Console.WriteLine("\nRécupération du profil Minecraft...");
                MinecraftProfileManager profileManager = new MinecraftProfileManager();
                MinecraftProfileResponse profile = await profileManager.GetProfileAsync(minecraftResult.AccessToken);
                _playerProfile = new PlayerProfile(profile.Name, profile.Id, minecraftResult.AccessToken, "edffcf9b-984b-4bb2-bb26-62143fd0172a", xuid ?? string.Empty);

                Console.WriteLine("Profil Minecraft récupéré !");
                Console.WriteLine($"Pseudo : {_playerProfile.Username}");
                Console.WriteLine($"UUID : {_playerProfile.UUID}");
                Console.WriteLine($"Type de compte : {_playerProfile.UserType}");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine();
                Console.WriteLine("Erreur lors d'une requête d'authentification.");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("Échec de l'authentification.");
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// Affiche la version de Minecraft actuellement sélectionnée dans la console.
        /// </summary>
        private void AfficherVersionSelectionnee()
        {
            Console.WriteLine($"Version sélectionnée : {_versionManager.SelectedVersion.Id}");
        }

        /// <summary>
        /// Affiche les versions disponibles de Minecraft dans la console.
        /// </summary>
        private void AfficherVersions()
        {
            Console.WriteLine("Versions disponibles :");

            IReadOnlyList<MinecraftVersion> versions = _versionManager.GetVersions();

            foreach (MinecraftVersion version in versions)
            {
                Console.WriteLine($"- {version.Id}");
            }
        }

        /// <summary>
        /// Permet à l'utilisateur de choisir une version de Minecraft parmi les versions disponibles.
        /// </summary>
        private void ChoisirVersion()
        {
            IReadOnlyList<MinecraftVersion> versions = _versionManager.GetVersions();

            Console.WriteLine("Choisissez une version :");
            Console.WriteLine();

            for (int i = 0; i < versions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {versions[i].Id}");
            }

            Console.WriteLine();
            Console.Write("Votre choix : ");

            string? choix = Console.ReadLine();

            if (int.TryParse(choix, out int numero))
            {
                if (numero >= 1 && numero <= versions.Count)
                {
                    _versionManager.SelectVersion(versions[numero - 1]);

                    Console.WriteLine();
                    Console.WriteLine($"Version sélectionnée : {_versionManager.SelectedVersion.Id}");
                }
                else
                {
                    Console.WriteLine("Numéro de version invalide.");
                }
            }
            else
            {
                Console.WriteLine("Veuillez entrer un nombre.");
            }
        }
        #endregion

        #region Methodes Publiques
        /// <summary>
        /// Lance le launcher et gère l'affichage du menu et les interactions avec l'utilisateur.
        /// </summary>
        public async Task Run()
        {
            while (_launcherOuvert)
            {
                Console.Clear();

                AfficherMenu();

                string? choix = LireChoix();

                await TraiterChoixAsync(choix);

                if (_launcherOuvert)
                {
                    Console.WriteLine();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }
        #endregion

        #region Methode de lancement minecraft
        /// <summary>
        /// Lance Minecraft avec la version actuellement sélectionnée.
        /// </summary>
        private async Task LancerMinecraftAsync()
        {
            Console.WriteLine(" ===============================================================");
            Console.WriteLine(" | Lancement de Minecraft avec la version sélectionnée...      |");
            Console.WriteLine(" ===============================================================");
            Console.WriteLine();

            // ---- Vérifie si Java est disponible
            if (!_javaManager.TryDetectJava())
            {
                Console.WriteLine("Java n'est pas disponible.");
                return;
            }
            if (!_javaManager.TryDetectJavaPath())
            {
                Console.WriteLine("Chemin de Java non trouvé.");
                return;
            }

            Console.WriteLine($"> Vérification de Java : \n " +
                $"- Version : {_javaManager.Version} \n " +
                $"- Chemin : {_javaManager.Path}");
            Console.WriteLine("--");
            // ----

            // ---- Vérifie si le répertoire du jeu est prêt
            if (!_gameDirectory.EnsureStructureExists())
            {
                Console.WriteLine("Impossible de préparer les répertoires de SCALDIUM.");
                return;
            }
            Console.WriteLine();
            Console.WriteLine("Préparation des fichiers Minecraft...");
            // ----
            // Télécharge les métadonnées de la version sélectionnée
            MinecraftVersionMetadata? metadata = await _versionManifestManager.DownloadVersionMetadataAsync(_versionManager.SelectedVersion.Id);
            if (metadata == null)
            {
                Console.WriteLine("La préparation de Minecraft a échoué. Lancement annulé.");
                return;
            }
            // ----
            // ---- Affiche les arguments conditionnels du jeu si disponibles
            if (metadata.Arguments != null)
            {
                Console.WriteLine("\nArguments conditionnels du jeu :");

                for (int i = 0; i < metadata.Arguments.Game.Count; i++)
                {
                    JsonElement argument = metadata.Arguments.Game[i];

                    if (argument.ValueKind == JsonValueKind.Object)
                    {
                        Console.WriteLine($"\nIndex : {i}");
                        Console.WriteLine(argument.GetRawText());
                    }
                }
            }
            // ----

            // Télécharge l'index des ressources pour la version sélectionnée
            AssetManager assetManager = new AssetManager(_gameDirectory);
            AssetIndexMetadata? assetIndex = await assetManager.DownloadAssetIndexAsync(metadata);

            if (assetIndex == null)
            {
                Console.WriteLine("Impossible de préparer les ressources.");
                return;
            }
            else
            {
                await assetManager.DownloadAllAssetsAsync(assetIndex);
            }
            // ----

            // Crée un profil de joueur pour le lancement de Minecraft
            if (_playerProfile == null)
            {
                Console.WriteLine("Aucun joueur authentifié. Veuillez vous connecter avant de lancer Minecraft.");
                return;
            }
            LaunchConfiguration configuration = new LaunchConfiguration(_versionManager.SelectedVersion, _playerProfile);

            // Création des arguments de lancement à partir de la configuration
            LaunchArguments arguments = new LaunchArguments(configuration, _gameDirectory, metadata);

            Console.WriteLine($"> Lancement de Minecraft : \n " +
                $"- Version : {configuration.Version.Id}\n " +
                $"- Mémoire maximale : {configuration.MaximumMemory} Mo");

            if (!_gameDirectory.EnsureStructureExists())
            {
                Console.WriteLine("Impossible de préparer les répertoires de SCALDIUM, Le lancement est annulé.");
                return;
            }

            // Mise en place des informations de démarrage pour le processus Java --------------------------------
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = _javaManager.Path;
            startInfo.UseShellExecute = false;
            startInfo.WorkingDirectory = _gameDirectory.RootPath;

            // Ajouter les arguments un par un.
            foreach (string argument in arguments.Arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }
            // ---------------------------------------------------------------------------------------------------

            // Démarrage du processus Minecraft
            Console.WriteLine();
            Console.WriteLine("Démarrage de Minecraft...");

            using Process? process = Process.Start(startInfo);

            if (process == null)
            {
                Console.WriteLine("Impossible de démarrer le processus Minecraft.");
                return;
            }

            Console.WriteLine($"Minecraft démarré (PID : {process.Id}).");
            Console.WriteLine("En attente de la fermeture de Minecraft...");

            // Attend la fermeture du jeu.
            await process.WaitForExitAsync();

            Console.WriteLine();
            Console.WriteLine($"Minecraft s'est fermé. Code de sortie : {process.ExitCode}");
        }
        #endregion
    }
}