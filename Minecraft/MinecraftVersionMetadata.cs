using System.Collections.Generic;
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

        [JsonPropertyName("libraries")]
        public List<MinecraftLibrary> Libraries { get; set; } = new();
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

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente une bibliothèque utilisée par une version spécifique de Minecraft, y compris son nom.
    /// </summary>
    public class MinecraftLibrary
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("downloads")]
        public MinecraftLibraryDownloads? Downloads { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente les informations de téléchargement d'une bibliothèque Minecraft, y compris l'artéfact associé.
    /// </summary>
    public class MinecraftLibraryDownloads
    {
        [JsonPropertyName("artifact")]
        public MinecraftLibraryArtifact? Artifact { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente un artéfact de bibliothèque Minecraft, y compris son chemin et son URL de téléchargement.
    /// </summary>
    public class MinecraftLibraryArtifact
    {
        [JsonPropertyName("path")]
        public string Path { get; set; } = "";

        [JsonPropertyName("url")]
        public string Url { get; set; } = "";

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }
    }
}