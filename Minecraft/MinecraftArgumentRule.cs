
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente un argument de lancement conditionnel.
    /// </summary>
    public class MinecraftArgumentRule
    {
        [JsonPropertyName("rules")]
        public List<MinecraftArgumentCondition> Rules { get; set; } = new();

        [JsonPropertyName("value")]
        public JsonElement Value { get; set; }
    }

    /// <summary>
    /// Représente une condition d'application d'un argument.
    /// </summary>
    public class MinecraftArgumentCondition
    {
        [JsonPropertyName("action")]
        public string Action { get; set; } = "";

        [JsonPropertyName("features")]
        public Dictionary<string, bool>? Features { get; set; }

        [JsonPropertyName("os")]
        public MinecraftArgumentOS? OS { get; set; }
    }

    /// <summary>
    /// Représente les critères liés au système d'exploitation.
    /// </summary>
    public class MinecraftArgumentOS
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }

        [JsonPropertyName("arch")]
        public string? Architecture { get; set; }
    }
}