using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    #region Constructeur
    public class AssetIndexMetadata
    {
        [JsonPropertyName("objects")]
        public Dictionary<string, AssetObject> Objects { get; set; } = new();
    }
    #endregion

    #region Classes publiques
    public class AssetObject
    {
        [JsonPropertyName("hash")]
        public string Hash { get; set; } = "";

        [JsonPropertyName("size")]
        public long Size { get; set; }
    }
    #endregion
}