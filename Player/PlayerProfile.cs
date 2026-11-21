
namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Représente le profil d'un joueur Minecraft.
    /// </summary>
    public class PlayerProfile
    {
        #region Champs publique
        public string Username { get; set; }
        public string UUID { get; private set; }
        public string AccessToken { get; set; } = "0";
        public string UserType { get; set; } = "legacy";
        #endregion

        #region Méthodes publique
        /// <summary>
        /// Crée un profil joueur et génère son UUID hors ligne.
        /// </summary>
        public PlayerProfile(string username)
        {
            Username = username;
            UUID = OfflinePlayerUUID.Generate(username);
        }
        #endregion
    }
}