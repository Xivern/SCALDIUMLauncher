using System.Text.Json.Serialization;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente les métadonnées d'une version spécifique de Minecraft, y compris son identifiant, sa classe principale et les informations sur la version de Java requise.
    /// </summary>
    public class MinecraftVersionMetadata
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("mainClass")]
        public string MainClass { get; set; } = "";

        [JsonPropertyName("javaVersion")]
        public JavaVersionMetadata? JavaVersion { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente les métadonnées de la version de Java requise pour exécuter une version spécifique de Minecraft, y compris le numéro de version majeur.
    /// </summary>
    public class JavaVersionMetadata
    {
        [JsonPropertyName("majorVersion")]
        public int MajorVersion { get; set; }
    }
}