
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente les arguments de lancement définis dans les métadonnées Minecraft.
    /// </summary>
    public class MinecraftArgumentsMetadata
    {
        [JsonPropertyName("game")]
        public List<JsonElement> Game { get; set; } = new();

        [JsonPropertyName("jvm")]
        public List<JsonElement> JVM { get; set; } = new();
    }
}