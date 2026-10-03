using System;
using LauncherMinecraftConsoleVersion.Minecraft;
using LauncherMinecraftConsoleVersion.Java;

namespace LauncherMinecraftConsoleVersion.Core
{
    /// <summary>
    /// Représente le launcher de Minecraft et gère l'affichage du menu et les interactions avec l'utilisateur.
    /// </summary>
    public class Launcher
    {
        #region Champs Privés
        private bool _launcherOuvert = true;
        private MinecraftVersion? _versionSelectionnee;

        private VersionManager _versionManager = new VersionManager();      // Instance de VersionManager pour gérer les versions de Minecraft
        private JavaManager _javaManager = new JavaManager();               // Instance de JavaManager pour gérer Java
        #endregion

        /// <summary>
        /// Lance le launcher et gère l'affichage du menu et les interactions avec l'utilisateur.
        /// </summary>
        public void Run()
        {
            while (_launcherOuvert)
            {
                Console.Clear();

                AfficherMenu();

                string? choix = LireChoix();

                TraiterChoix(choix);

                if (_launcherOuvert)
                {
                    Console.WriteLine();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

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
            Console.WriteLine("4. Quitter");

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
        /// Traite le choix de l'utilisateur en fonction de l'option sélectionnée dans le menu.
        /// </summary>
        /// <param name="choix">Le choix de l'utilisateur.</param>
        private void TraiterChoix(string? choix)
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
                    LancerMinecraft();
                    break;

                case "4":
                    _launcherOuvert = false;
                    Console.WriteLine("Fermeture du launcher...");
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }

        /// <summary>
        /// Affiche la version de Minecraft actuellement sélectionnée dans la console.
        /// </summary>
        private void AfficherVersionSelectionnee()
        {
            if (_versionSelectionnee is null)
            {
                Console.WriteLine("Version sélectionnée : Aucune");
            }
            else
            {
                Console.WriteLine($"Version sélectionnée : {_versionSelectionnee.Id}");
            }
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
                    _versionSelectionnee = versions[numero - 1];

                    Console.WriteLine();
                    Console.WriteLine(
                        $"Version sélectionnée : {_versionSelectionnee.Id}"
                    );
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

        /// <summary>
        /// Lance Minecraft avec la version sélectionnée. Si aucune version n'est sélectionnée, affiche un message d'erreur.
        /// </summary>
        private void LancerMinecraft()
        {
            // Vérifie si une version est sélectionnée avant de lancer Minecraft
            if (_versionSelectionnee is null)
            {
                Console.WriteLine("Veuillez sélectionner une version avant de lancer Minecraft.");
                return;
            }

            // Création de la configuration de lancement avec la version sélectionnée
            LaunchConfiguration configuration = new LaunchConfiguration(_versionSelectionnee);

            // Vérifie si Java est disponible
            bool javaDisponible = _javaManager.IsJavaAvailable();

            if (!javaDisponible)
            {
                Console.WriteLine("Java n'est pas disponible.");
                return;
            }

            Console.WriteLine("Java est disponible.");

            Console.WriteLine($"Lancement de Minecraft {configuration.Version.Id}...");
        }
    }
}