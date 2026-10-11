using System;
using System.Diagnostics;

namespace LauncherMinecraftConsoleVersion.Java
{
    public class JavaManager
    {
        /// <summary>
        /// Version de Java détectée sur le système.
        /// </summary>
        public string? Version { get; private set; }
        /// <summary>
        /// Chemin d'installation de Java détecté sur le système.
        /// </summary>
        public string? Path { get; private set; }

        /// <summary>
        /// Vérifie si Java est installé sur le système et récupère sa version.
        /// </summary>
        /// <returns>True si Java a été détecté, false sinon.</returns>
        public bool TryDetectJava()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = "java";
            startInfo.Arguments = "-version";
            startInfo.RedirectStandardError = true;

            try
            {
                Process? process = Process.Start(startInfo);

                // Vérifie si le processus a été lancé avec succès
                if (process == null)
                {
                    return false;
                }
                string sortie = process.StandardError.ReadToEnd();
                process.WaitForExit();

                int debutGuillemet = sortie.IndexOf('"');

                // Vérifie si le guillemet ouvrant a été trouvé
                if (debutGuillemet == -1)
                {
                    return false;
                }

                int debutVersion = debutGuillemet + 1;
                int finVersion = sortie.IndexOf('"', debutVersion);

                // Vérifie si le guillemet fermant a été trouvé
                if (finVersion == -1)
                {
                    return false;
                }

                Version = sortie.Substring(debutVersion, finVersion - debutVersion);

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erreur lors du lancement de Java : {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Vérifie si le chemin d'installation de Java est disponible sur le système puis le récupère.
        /// </summary>
        /// <returns></returns>
        public bool TryDetectJavaPath()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = "where.exe";
            startInfo.Arguments = "java";
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;

            try
            {
                using Process? process = Process.Start(startInfo);

                if (process == null)
                {
                    return false;
                }

                string sortie = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    return false;
                }

                string[] chemins = sortie.Split( new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                if (chemins.Length == 0)
                {
                    return false;
                }

                Path = chemins[0].Trim();

                Console.WriteLine($"Chemin de Java : {Path}");

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(
                    $"Erreur lors de la recherche du chemin de Java : {e.Message}"
                );

                return false;
            }
        }
    }
}