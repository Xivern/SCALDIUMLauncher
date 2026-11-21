using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    #region Constructeur
    /// <summary>
    /// Représente les métadonnées d'une version spécifique de Minecraft.
    /// </summary>
    public class MinecraftVersionMetadata
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("mainClass")]
        public string MainClass { get; set; } = "";

        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("arguments")]
        public MinecraftArgumentsMetadata? Arguments { get; set; }

        [JsonPropertyName("javaVersion")]
        public JavaVersionMetadata? JavaVersion { get; set; }

        [JsonPropertyName("libraries")]
        public List<MinecraftLibrary> Libraries { get; set; } = new();

        [JsonPropertyName("downloads")]
        public MinecraftVersionDownloads? Downloads { get; set; }

        [JsonPropertyName("assets")]
        public string Assets { get; set; } = "";

        [JsonPropertyName("assetIndex")]
        public MinecraftAssetIndex? AssetIndex { get; set; }
    }
    #endregion

    #region Classes publiques

    #region Métadonnées Java
    /// <summary>
    /// Représente la version majeure de Java requise par Minecraft.
    /// </summary>
    public class JavaVersionMetadata
    {
        [JsonPropertyName("majorVersion")]
        public int MajorVersion { get; set; }
    }
    #endregion

    #region Téléchargement du client Minecraft
    /// <summary>
    /// Représente les fichiers téléchargeables d'une version de Minecraft.
    /// </summary>
    public class MinecraftVersionDownloads
    {
        [JsonPropertyName("client")]
        public MinecraftClientDownload? Client { get; set; }
    }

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
    #endregion

    #region Bibliothèques Minecraft
    /// <summary>
    /// Représente une bibliothèque utilisée par Minecraft.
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

    /// <summary>
    /// Représente les fichiers téléchargeables d'une bibliothèque.
    /// </summary>
    public class MinecraftLibraryDownloads
    {
        [JsonPropertyName("artifact")]
        public MinecraftLibraryArtifact? Artifact { get; set; }

        [JsonPropertyName("classifiers")]
        public Dictionary<string, MinecraftLibraryArtifact>? Classifiers { get; set; }
    }

    /// <summary>
    /// Représente un artefact de bibliothèque Minecraft.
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
    #endregion

    #region Règles de compatibilité des bibliothèques
    /// <summary>
    /// Représente une règle de compatibilité d'une bibliothèque.
    /// </summary>
    public class MinecraftLibraryRule
    {
        [JsonPropertyName("action")]
        public string Action { get; set; } = "";

        [JsonPropertyName("os")]
        public MinecraftLibraryRuleOS? OS { get; set; }
    }

    /// <summary>
    /// Représente les conditions du système d'exploitation.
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
    #endregion

    #region Ressources Minecraft
    /// <summary>
    /// Représente l'index des ressources d'une version de Minecraft.
    /// </summary>
    public class MinecraftAssetIndex
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("url")]
        public string Url { get; set; } = "";

        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("totalSize")]
        public long TotalSize { get; set; }
    }
    #endregion
    
    #endregion
}