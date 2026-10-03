using System;
using System.Diagnostics;

namespace LauncherMinecraftConsoleVersion.Java
{
    public class JavaManager
    {
        /// <summary>
        /// Vérifie si Java est disponible sur le système.
        /// </summary>
        /// <returns>True si Java est disponible, false sinon.</returns>
        public bool IsJavaAvailable()
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();

            startInfo.FileName = "java";
            startInfo.Arguments = "-version";

            try
            {
                Process.Start(startInfo);
                return true;
            }
            catch(Exception e)
            {
                Console.WriteLine($"Erreur lors du lancement de Java : {e.Message}");
                return false;
            }
        }
    }
}