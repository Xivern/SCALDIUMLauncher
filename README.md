============================================================
SCALDIUM LAUNCHER
=================

Launcher Minecraft dédié à l'environnement SCALDIUM.

SCALDIUM Launcher a pour objectif de gérer et préparer
l'environnement Minecraft nécessaire à la connexion au serveur
SCALDIUM.

Le launcher contrôle progressivement les différents éléments
nécessaires au lancement du jeu :

```
Java
Minecraft
Configuration de lancement
Modloader
Mods
Configuration serveur
Mises à jour
```

============================================================
STRUCTURE
=========

LauncherMinecraftConsoleVersion/
|
+-- Program.cs
|
+-- Core/
|   +-- Launcher.cs
|
+-- Java/
|   +-- JavaManager.cs
|
+-- Minecraft/
+-- MinecraftVersion.cs
+-- VersionManager.cs
+-- LaunchConfiguration.cs

============================================================
PROGRAM.CS
==========

Rôle :
Point d'entrée du launcher.

Program.cs initialise le launcher et démarre son exécution.

Il ne contient pas la logique de fonctionnement du launcher.

Fonctionnement :

```
Program
   |
   +--> crée Launcher
   |
   +--> démarre Launcher.Run()
```

============================================================
LAUNCHER.CS
===========

Rôle :
Orchestrateur principal du launcher.

Launcher coordonne les différentes fonctionnalités nécessaires
au fonctionnement du programme.

Il est notamment responsable de :

```
- afficher le menu principal
- gérer les interactions utilisateur
- afficher les informations du launcher
- gérer la sélection d'une version
- préparer le lancement de Minecraft
- coordonner les différents gestionnaires
```

Launcher ne gère pas directement les détails propres à chaque
fonctionnalité.

Il délègue ces responsabilités aux classes spécialisées.

Exemple :

```
Launcher
   |
   +--> VersionManager
   |
   +--> JavaManager
   |
   +--> LaunchConfiguration
```

============================================================
JAVAMANAGER.CS
==============

Rôle :
Gestion de l'environnement Java.

JavaManager vérifie la disponibilité de Java sur la machine
et récupère les informations nécessaires à son utilisation.

Responsabilités actuelles :

```
- détecter Java
- exécuter "java -version"
- récupérer la sortie de Java
- déterminer la version installée
- indiquer si Java est disponible
```

Exemple :

```
JavaManager
    |
    +--> recherche Java
    |
    +--> exécute java -version
    |
    +--> récupère la version
    |
    +--> retourne le résultat au Launcher
```

À terme, JavaManager pourra également gérer le chemin exact
vers l'exécutable Java utilisé pour Minecraft.

============================================================
MINECRAFTVERSION.CS
===================

Rôle :
Représenter une version de Minecraft.

MinecraftVersion définit l'identité d'une version Minecraft
utilisée par le launcher.

Exemple :

```
MinecraftVersion
    |
    +--> Id : "1.21.1"
```

Cette classe représente uniquement les informations propres
à une version.

Elle pourra évoluer afin de contenir les informations nécessaires
à la gestion complète d'une version Minecraft.

============================================================
VERSIONMANAGER.CS
=================

Rôle :
Gérer les versions Minecraft disponibles dans le launcher.

VersionManager constitue la source de référence concernant
les versions utilisables par SCALDIUM.

Responsabilités :

```
- stocker les versions disponibles
- définir la version par défaut
- conserver la version actuellement sélectionnée
- permettre la sélection d'une version
- vérifier qu'une version est disponible
```

Fonctionnement :

```
Versions disponibles
        |
        v
   VersionManager
        |
        +--> DefaultVersion
        |
        +--> SelectedVersion
```

Le launcher ne manipule donc pas directement la version
sélectionnée.

VersionManager est responsable de cette information.

============================================================
LAUNCHCONFIGURATION.CS
======================

Rôle :
Définir les paramètres nécessaires au lancement de Minecraft.

LaunchConfiguration représente la configuration utilisée
pour une session de lancement.

Paramètres actuels :

```
Version
    Version Minecraft à lancer.

MaximumMemory
    Quantité maximale de mémoire attribuée à Minecraft.
```

Exemple :

```
Version        : 1.21.1
MaximumMemory  : 4096 Mo
```

Cette classe permet de centraliser les paramètres de lancement
au lieu de les gérer directement dans Launcher.

============================================================
FLUX DE FONCTIONNEMENT
======================

Au démarrage :

```
Program.cs
    |
    v
Launcher
    |
    v
Affichage du menu
    |
    v
Sélection de la version
    |
    v
VersionManager
    |
    v
Version Minecraft sélectionnée
    |
    v
Vérification de Java
    |
    v
JavaManager
    |
    v
Création de LaunchConfiguration
    |
    v
Préparation du lancement Minecraft
```

============================================================
PRINCIPES
=========

Le launcher repose sur une séparation des responsabilités.

Chaque composant possède un rôle précis :

```
Program.cs
    Point d'entrée.

Launcher.cs
    Coordination générale.

JavaManager.cs
    Gestion de Java.

MinecraftVersion.cs
    Représentation d'une version Minecraft.

VersionManager.cs
    Gestion des versions Minecraft.

LaunchConfiguration.cs
    Paramètres d'une session de lancement.
```

Cette organisation permet d'ajouter progressivement de nouvelles
fonctionnalités sans concentrer toute la logique dans Launcher.

============================================================
ÉVOLUTION DU LAUNCHER
=====================

L'architecture est destinée à évoluer vers une gestion complète
de l'environnement SCALDIUM.

Éléments prévus :

```
Core/
    Launcher.cs

Java/
    JavaManager.cs

Minecraft/
    MinecraftVersion.cs
    VersionManager.cs
    LaunchConfiguration.cs
    LaunchArguments.cs

Modding/
    ModLoader.cs
    ModManager.cs
    Mod.cs

Server/
    ServerProfile.cs
    ServerManager.cs

Updates/
    UpdateManager.cs
```

============================================================
FONCTIONNEMENT FINAL
====================

Le fonctionnement cible de SCALDIUM Launcher sera :

```
1. Démarrage du launcher
          |
          v
2. Vérification de l'environnement
          |
          v
3. Détermination de la configuration serveur
          |
          v
4. Vérification de Minecraft
          |
          v
5. Vérification du modloader
          |
          v
6. Vérification des mods
          |
          v
7. Téléchargement des éléments manquants
          |
          v
8. Mise à jour des éléments nécessaires
          |
          v
9. Préparation de la configuration de lancement
          |
          v
10. Lancement de Minecraft
          |
          v
11. Connexion au serveur SCALDIUM
```

============================================================
OBJECTIF
========

SCALDIUM Launcher doit permettre de maintenir automatiquement
un environnement Minecraft cohérent avec le serveur SCALDIUM.

Le launcher contrôlera notamment :

```
- la version de Minecraft
- la version de Java
- le modloader utilisé
- les mods nécessaires
- les versions des fichiers
- les mises à jour
- la configuration du serveur
```

L'objectif est que le joueur puisse lancer SCALDIUM depuis
le launcher sans avoir à gérer manuellement l'installation,
la configuration ou la mise à jour de l'environnement requis.
=============================================================