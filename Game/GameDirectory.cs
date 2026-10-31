using System;
using System.IO;

namespace LauncherMinecraftConsoleVersion.Game
{
    /// <summary>
    /// Représente le répertoire racine du jeu Minecraft et fournit des méthodes pour accéder aux chemins de fichiers et de dossiers spécifiques au jeu.
    /// </summary>
    public class GameDirectory
    {
        #region Champs publiques
        public string RootPath { get; }                                         // Chemin racine du répertoire du jeu Minecraft
        public string VersionsPath => Path.Combine(RootPath, "versions");       // Chemin du répertoire des versions de Minecraft
        public string LibrariesPath => Path.Combine(RootPath, "libraries");     // Chemin du répertoire des bibliothèques de Minecraft
        public string AssetsPath => Path.Combine(RootPath, "assets");           // Chemin du répertoire des ressources de Minecraft
        public string ProfilesPath => Path.Combine(RootPath, "profiles");       // Chemin du répertoire des profils de Minecraft

        public string AssetsIndexesPath => Path.Combine(AssetsPath, "indexes"); // Chemin du répertoire des index de ressources pour les versions de Minecraft
        public string AssetsObjectsPath => Path.Combine(AssetsPath, "objects"); // Chemin du répertoire des objets de ressources pour les versions de Minecraft

        public string NativesPath(string versionId) => Path.Combine(RootPath, "natives", versionId);        // Chemin du répertoire des natives pour une version spécifique de Minecraft
        #endregion

        #region Constructeur
        /// <summary>
        /// Initialise une nouvelle instance de la classe GameDirectory et définit le chemin racine du jeu Minecraft dans le répertoire AppData de l'utilisateur.
        /// </summary>
        public GameDirectory()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            RootPath = Path.Combine(appDataPath, ".scaldium");
        }
        #endregion

        #region Méthodes publiques
        /// <summary>
        /// Garantit l'existence de la structure de répertoires du jeu (versions, bibliothèques, ressources, profils).
        /// </summary>
        /// <returns>True si tous les répertoires existent ou ont été créés, false sinon.</returns>
        public bool EnsureStructureExists()
        {
            if (!EnsureRootPathExists())
            {
                return false;
            }

            try
            {
                Directory.CreateDirectory(VersionsPath);
                Directory.CreateDirectory(LibrariesPath);
                Directory.CreateDirectory(AssetsPath);
                Directory.CreateDirectory(ProfilesPath);
                Directory.CreateDirectory(AssetsIndexesPath);
                Directory.CreateDirectory(AssetsObjectsPath);

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Une erreur s'est produite lors de la création des dossiers complémentaires de jeu : " + e.Message);

                return false;
            }
        }

        /// <summary>
        /// Obtient le chemin complet du fichier JAR du client Minecraft pour une version spécifique.
        /// </summary>
        /// <param name="versionId"></param>
        /// <returns></returns>
        public string GetVersionClientPath(string versionId)
        {
            return Path.Combine(VersionsPath, versionId, $"{versionId}.jar");
        }
        #endregion

        #region Méthodes privées
        /// <summary>
        /// Garantit l'existence du répertoire racine du jeu.
        /// </summary>
        /// <returns>True si le répertoire existe ou a été créé, false sinon.</returns>
        private bool EnsureRootPathExists()
        {
            try
            {
                Directory.CreateDirectory(RootPath);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Une erreur s'est produite lors de la création du dossier de jeu : " + e.Message);
                return false;
            }
        }
        #endregion
    }
}