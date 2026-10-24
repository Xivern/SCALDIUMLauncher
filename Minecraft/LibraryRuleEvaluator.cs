using System;
using System.Runtime.InteropServices;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Représente un évaluateur de règles pour les bibliothèques Minecraft, permettant de déterminer si une bibliothèque est autorisée ou non en fonction des règles définies dans les métadonnées de la version.
    /// </summary>
    public class LibraryRuleEvaluator
    {
        private readonly string _operatingSystem;           // Nom du système d'exploitation actuel (windows, linux, osx, unknown)
        private readonly string _architecture;              // Architecture du système d'exploitation actuel (x86, x64, arm, etc.)

        /// <summary>
        /// Initialise une nouvelle instance de la classe LibraryRuleEvaluator et détermine le système d'exploitation actuel pour l'évaluation des règles.
        /// </summary>
        public LibraryRuleEvaluator()
        {
            // Déterminer le système d'exploitation actuel
            if (OperatingSystem.IsWindows())
                _operatingSystem = "windows";
            else if (OperatingSystem.IsLinux())
                _operatingSystem = "linux";
            else if (OperatingSystem.IsMacOS())
                _operatingSystem = "osx";
            else
                _operatingSystem = "unknown";

            // Déterminer l'architecture du système d'exploitation actuel
            if (RuntimeInformation.OSArchitecture == Architecture.X64)
                _architecture = "x86_64";
            else if (RuntimeInformation.OSArchitecture == Architecture.X86)
                _architecture = "x86";
            else if (RuntimeInformation.OSArchitecture == Architecture.Arm64)
                _architecture = "arm64";
            else if (RuntimeInformation.OSArchitecture == Architecture.Arm)
                _architecture = "arm";
            else
                _architecture = "unknown";
        }

        /// <summary>
        /// Détermine si une bibliothèque Minecraft est compatible avec l'architecture du système d'exploitation actuel en fonction de son nom.
        /// </summary>
        /// <param name="library"></param>
        /// <returns></returns>
        public bool IsArchitectureCompatible(MinecraftLibrary library)
        {
            string name = library.Name.ToLowerInvariant();

            // Les natives Windows ARM64 ne sont pas adaptées à Windows x64.
            if (name.Contains("natives-windows-arm64") && _architecture != "arm64")
            {
                return false;
            }

            // Les natives Windows x86 sont destinées à Windows 32 bits.
            if (name.Contains("natives-windows-x86") && _architecture != "x86")
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Détermine si une bibliothèque Minecraft est autorisée en fonction des règles définies dans les métadonnées de la version.
        /// </summary>
        /// <param name="library"></param>
        /// <returns></returns>
        public bool IsAllowed(MinecraftLibrary library)
        {
            // Sans règles, la bibliothèque est autorisée.
            if (library.Rules == null || library.Rules.Count == 0)
            {
                return true;
            }

            // Avec des règles, on part de l'état interdit.
            bool allowed = false;

            foreach (MinecraftLibraryRule rule in library.Rules)
            {
                if (rule.OS != null)
                {
                    // Vérifier le nom du système d'exploitation.
                    if (!string.IsNullOrWhiteSpace(rule.OS.Name) && !string.Equals(rule.OS.Name, _operatingSystem, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Vérifier l'architecture si la règle en précise une.
                    if (!string.IsNullOrWhiteSpace(rule.OS.Architecture) && !string.Equals(rule.OS.Architecture, _architecture, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                if (rule.Action == "allow")
                {
                    allowed = true;
                }
                else if (rule.Action == "disallow")
                {
                    allowed = false;
                }
            }
            return allowed;
        }
    }
}