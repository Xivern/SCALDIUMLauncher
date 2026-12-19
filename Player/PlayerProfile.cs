namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Représente le profil d'un joueur Minecraft.
    /// </summary>
    public class PlayerProfile
    {
        #region Propriétés publiques

        public string Username { get; set; }
        public string UUID { get; private set; }
        public string AccessToken { get; set; } = string.Empty;
        public string UserType { get; set; } = "legacy";
        public string ClientId { get; private set; } = string.Empty;
        public string Xuid { get; private set; } = string.Empty;

        /// <summary>
        /// Indique si le joueur possède un profil Minecraft officiel.
        /// </summary>
        public bool IsPremium { get; private set; }

        #endregion

        #region Constructeurs

        /// <summary>
        /// Crée un profil joueur hors ligne.
        /// </summary>
        public PlayerProfile(string username)
        {
            Username = username;
            UUID = OfflinePlayerUUID.Generate(username);
            IsPremium = false;
        }

        /// <summary>
        /// Crée un profil joueur officiel.
        /// </summary>
        public PlayerProfile(string username, string uuid, string accessToken, string clientId, string xuid)
        {
            Username = username;
            UUID = uuid;
            AccessToken = accessToken;
            ClientId = clientId;
            Xuid = xuid;
            UserType = "msa";
            IsPremium = true;
        }

        #endregion
    }
}