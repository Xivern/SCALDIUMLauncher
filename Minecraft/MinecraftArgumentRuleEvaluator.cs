
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    /// <summary>
    /// Évalue les règles conditionnelles des arguments Minecraft.
    /// </summary>
    public class MinecraftArgumentRuleEvaluator
    {
        /// <summary>
        /// Détermine si un argument est autorisé sur cette machine.
        /// </summary>
        public bool IsAllowed(List<MinecraftArgumentCondition> rules, Dictionary<string, bool> features)
        {
            // Sans règles, l'argument est autorisé.
            if (rules.Count == 0)
                return true;

            // Avec des règles, le résultat est refusé par défaut.
            bool allowed = false;

            foreach (MinecraftArgumentCondition rule in rules)
            {
                if (!MatchesCondition(rule, features))
                    continue;

                if (rule.Action == "allow")
                    allowed = true;
                else if (rule.Action == "disallow")
                    allowed = false;
            }

            return allowed;
        }

        /// <summary>
        /// Vérifie si une condition correspond à la machine actuelle.
        /// </summary>
        private bool MatchesCondition(MinecraftArgumentCondition condition, Dictionary<string, bool> features)
        {
            // Vérification des fonctionnalités.
            if (condition.Features != null)
            {
                foreach (var feature in condition.Features)
                {
                    bool currentValue = features.TryGetValue(
                        feature.Key, out bool value) && value;

                    if (currentValue != feature.Value)
                        return false;
                }
            }

            // Vérification du système d'exploitation.
            if (condition.OS != null)
            {
                string osName = GetOperatingSystemName();

                if (condition.OS.Name != null &&
                    condition.OS.Name != osName)
                    return false;

                if (condition.OS.Version != null &&
                    !Regex.IsMatch(
                        Environment.OSVersion.VersionString,
                        condition.OS.Version))
                    return false;

                if (condition.OS.Architecture != null &&
                    !Regex.IsMatch(
                        GetOperatingSystemArchitecture(),
                        condition.OS.Architecture))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Obtient le nom du système d'exploitation actuel.
        /// </summary>
        /// <returns></returns>
        private string GetOperatingSystemName()
        {
            if (OperatingSystem.IsWindows())
                return "windows";

            if (OperatingSystem.IsMacOS())
                return "osx";

            if (OperatingSystem.IsLinux())
                return "linux";

            return "unknown";
        }

        /// <summary>
        /// Obtient l'architecture du système d'exploitation actuel.
        /// </summary>
        /// <returns></returns>
        private string GetOperatingSystemArchitecture()
        {
            return RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.X64 => "amd64",
                Architecture.X86 => "x86",
                Architecture.Arm64 => "aarch64",
                Architecture.Arm => "arm",
                _ => "unknown"
            };
        }
    }
}