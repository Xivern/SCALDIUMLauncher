using System;
using System.Collections.Generic;
using System.Text;

namespace LauncherMinecraftConsoleVersion.Core
{
    public class Launcher
    {
        public void Run()
        {
            bool launcherOuvert = true;

            while (launcherOuvert)
            {
                Console.Clear();

                Console.WriteLine("===============================");
                Console.WriteLine("       SCALDIUM Launcher       ");
                Console.WriteLine("===============================");
                Console.WriteLine();

                Console.WriteLine("1. Afficher les versions");
                Console.WriteLine("2. Choisir une version");
                Console.WriteLine("3. Lancer Minecraft");
                Console.WriteLine("4. Quitter");

                Console.WriteLine();
                Console.Write("Votre choix : ");

                string? choix = Console.ReadLine();

                Console.WriteLine();

                switch (choix)
                {
                    case "1":
                        Console.WriteLine("Versions disponibles :");
                        Console.WriteLine("- 1.21.8");
                        Console.WriteLine("- 1.21.5");
                        Console.WriteLine("- 1.20.1");
                        break;

                    case "2":
                        Console.WriteLine("Sélection d'une version...");
                        break;

                    case "3":
                        Console.WriteLine("Lancement de Minecraft...");
                        break;

                    case "4":
                        launcherOuvert = false;
                        Console.WriteLine("Fermeture du launcher...");
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }

                if (launcherOuvert)
                {
                    Console.WriteLine();
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }
    }
}