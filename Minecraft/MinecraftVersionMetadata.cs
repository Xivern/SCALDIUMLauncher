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

        [JsonPropertyName("downloads")]
        public MinecraftVersionDownloads? Downloads { get; set; }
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
    /// Représente les fichiers téléchargeables d'une version de Minecraft.
    /// </summary>
    public class MinecraftVersionDownloads
    {
        [JsonPropertyName("client")]
        public MinecraftClientDownload? Client { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente le fichier JAR du client Minecraft.
    /// </summary>
    public class MinecraftClientDownload
    {
        [JsonPropertyName("url")]
        public string Url { get; set; } = "";

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }

        [JsonPropertyName("size")]
        public long Size { get; set; }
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

        [JsonPropertyName("rules")]
        public List<MinecraftLibraryRule>? Rules { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente les fichiers téléchargeables d'une bibliothèque Minecraft, y compris l'artéfact principal et les classifiers optionnels.
    /// </summary>
    public class MinecraftLibraryDownloads
    {
        [JsonPropertyName("artifact")]
        public MinecraftLibraryArtifact? Artifact { get; set; }

        [JsonPropertyName("classifiers")]
        public Dictionary<string, MinecraftLibraryArtifact>? Classifiers { get; set; }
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

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente une règle de bibliothèque Minecraft, y compris l'action à effectuer et les conditions du système d'exploitation.
    /// </summary>
    public class MinecraftLibraryRule
    {
        [JsonPropertyName("action")]
        public string Action { get; set; } = "";

        [JsonPropertyName("os")]
        public MinecraftLibraryRuleOS? OS { get; set; }
    }

    // ------------------------------------------------------------------

    /// <summary>
    /// Représente les conditions du système d'exploitation pour une règle de bibliothèque Minecraft, y compris le nom, l'architecture et la version du système d'exploitation.
    /// </summary>
    public class MinecraftLibraryRuleOS
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("arch")]
        public string? Architecture { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }
    }
}