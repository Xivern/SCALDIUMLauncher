# SCALDIUM

**SCALDIUM** est un launcher Minecraft personnalisé développé en C# avec .NET. Il a pour objectif de proposer une solution centralisée pour gérer le lancement de Minecraft, les versions du jeu et, à terme, les configurations nécessaires pour rejoindre un serveur moddé.

Le projet est actuellement en développement.

## Objectifs du projet

SCALDIUM vise à proposer les fonctionnalités suivantes :

- **Gestion des versions Minecraft** : rechercher, sélectionner et préparer les versions du jeu.
- **Détection de Java** : vérifier la disponibilité de Java et identifier son chemin d'exécution.
- **Gestion des répertoires** : organiser les fichiers du jeu dans un espace dédié à SCALDIUM.
- **Récupération des métadonnées officielles** : consulter le manifeste Minecraft et récupérer les informations propres à une version.
- **Préparation du lancement** : construire les arguments et réunir les fichiers nécessaires à l'exécution du jeu.
- **Gestion des profils de jeu** : prévoir des configurations adaptées aux différents environnements.
- **Support du modding** : intégrer progressivement la gestion des loaders et des mods nécessaires au serveur ciblé.

## État du développement

### Fonctionnalités implémentées

- [x] Structure initiale du launcher en C#.
- [x] Menu console pour naviguer entre les options du launcher.
- [x] Liste des versions configurées dans le launcher.
- [x] Sélection et mémorisation de la version choisie.
- [x] Détection de Java et récupération de sa version.
- [x] Recherche du chemin de l'exécutable Java sous Windows.
- [x] Création des répertoires de travail de SCALDIUM.
- [x] Requête HTTP vers le manifeste officiel des versions Minecraft.
- [x] Recherche d'une version précise dans le manifeste.
- [x] Téléchargement des métadonnées propres à une version.
- [x] Lecture des informations de version, de classe principale et de version majeure de Java.

### En cours de développement

- [ ] Intégration du manifeste distant au gestionnaire de versions.
- [ ] Téléchargement et vérification des fichiers nécessaires à Minecraft.
- [ ] Préparation des bibliothèques et du classpath.
- [ ] Génération des arguments de lancement à partir des métadonnées officielles.
- [ ] Lancement fonctionnel de Minecraft.
- [ ] Vérification de la compatibilité entre la version du jeu et Java.

### Fonctionnalités prévues

- [ ] Gestion des profils et configurations de jeu.
- [ ] Intégration d'un loader de mods adapté au serveur ciblé.
- [ ] Installation, mise à jour et vérification des mods.
- [ ] Synchronisation des fichiers avec la configuration du serveur.
- [ ] Interface graphique.
- [ ] Amélioration des messages d'erreur et du suivi des téléchargements.

## Version Minecraft ciblée

La première version ciblée pour le développement est **Minecraft Java Edition 1.21.1**.

SCALDIUM utilise les métadonnées officielles de Minecraft pour identifier les versions et obtenir les informations nécessaires à leur préparation.

La configuration actuelle indique que Minecraft 1.21.1 requiert Java 21. La gestion complète des fichiers, des bibliothèques et des arguments de lancement reste à finaliser.

## Architecture du projet

L'organisation actuelle sépare progressivement les responsabilités du launcher :

```text
LauncherMinecraftConsoleVersion/
├── Program.cs
├── Core/
│   └── Launcher.cs
├── Java/
│   └── JavaManager.cs
├── Minecraft/
│   ├── MinecraftVersion.cs
│   ├── VersionManager.cs
│   ├── LaunchConfiguration.cs
│   ├── LaunchArguments.cs
│   ├── VersionManifestManager.cs
│   └── MinecraftVersionMetadata.cs
└── Game/
    └── GameDirectory.cs
```

*Cette arborescence représente l'organisation prévue à partir des fichiers actuellement présentés. Elle doit être ajustée si les noms ou emplacements réels diffèrent.*

### Responsabilités des composants

| Composant | Responsabilité |
|---|---|
| `Program` | Point d'entrée de l'application. |
| `Launcher` | Gère le menu console et coordonne les opérations. |
| `JavaManager` | Vérifie la disponibilité de Java et identifie son exécutable. |
| `MinecraftVersion` | Représente une version Minecraft. |
| `VersionManager` | Gère les versions disponibles et la version sélectionnée. |
| `LaunchConfiguration` | Regroupe les paramètres de lancement. |
| `LaunchArguments` | Prépare les arguments du processus de lancement. |
| `VersionManifestManager` | Récupère le manifeste et les métadonnées des versions. |
| `MinecraftVersionMetadata` | Représente les informations extraites des métadonnées Minecraft. |
| `GameDirectory` | Définit et prépare les répertoires de travail du jeu. |

## Répertoires du jeu

SCALDIUM utilise un répertoire dédié nommé `.scaldium`, situé dans le dossier de données de l'utilisateur.

La structure prévue comprend :

```text
.sc​aldium/
├── versions/
├── libraries/
├── assets/
└── profiles/
```

Ces répertoires sont destinés à accueillir les fichiers de Minecraft, ses bibliothèques, ses ressources et les profils de configuration.

La structure pourra évoluer selon les besoins du loader et du serveur ciblé.

## Technologies utilisées

- **C#**
- **.NET**
- **System.Net.Http** pour les requêtes HTTP.
- **System.Text.Json** pour la lecture des métadonnées JSON.
- **System.Diagnostics** pour la détection et l'exécution des processus.
- **API de métadonnées Minecraft** pour obtenir les informations des versions.

## Lancer le projet

### Prérequis

- Un environnement compatible avec la version de .NET ciblée par le projet.
- Windows pour les fonctionnalités actuelles de recherche du chemin Java via `where.exe`.
- Java installé et accessible depuis le système pour les tests de détection et de lancement.

### Exécution

1. Cloner le dépôt.
2. Ouvrir le projet dans Visual Studio ou un environnement compatible avec .NET.
3. Vérifier que les dépendances et le SDK .NET requis sont installés.
4. Compiler puis exécuter l'application.

Le lancement complet de Minecraft n'est pas encore opérationnel. Les tests actuels valident principalement le menu console, la détection de Java, la préparation des répertoires et la récupération des métadonnées.

## Philosophie du projet

SCALDIUM est conçu autour d'une architecture modulaire : chaque composant possède une responsabilité définie afin de faciliter les évolutions, la maintenance et l'ajout de nouvelles fonctionnalités.

L'objectif est de construire progressivement un launcher fiable, capable de préparer et de lancer une installation Minecraft adaptée à un environnement de jeu spécifique.

## Licence

Aucune licence n'est définie pour le moment. Une licence pourra être ajoutée lorsque les conditions de distribution du projet auront été déterminées.
