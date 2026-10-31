# SCALDIUM

**SCALDIUM** est un launcher Minecraft personnalisé développé en C# avec .NET. Son objectif est de proposer une solution centralisée pour préparer et lancer Minecraft Java Edition, gérer les versions du jeu et, à terme, simplifier la configuration nécessaire pour rejoindre un serveur moddé.

Le projet est actuellement en développement. Il permet déjà de récupérer les métadonnées officielles de Minecraft, de télécharger et vérifier les fichiers nécessaires à une installation, de préparer les bibliothèques Java, les ressources et les natives du jeu.

Le développement se concentre désormais sur la finalisation des arguments de lancement et l'exécution réelle de Minecraft.

## Objectifs du projet

SCALDIUM vise à proposer les fonctionnalités suivantes :

- **Gestion des versions Minecraft** : rechercher, sélectionner et préparer les versions du jeu.
- **Détection de Java** : vérifier la disponibilité de Java, identifier sa version et retrouver son exécutable.
- **Gestion des répertoires** : organiser les fichiers du jeu dans un espace dédié à SCALDIUM.
- **Récupération des métadonnées officielles** : consulter le manifeste Minecraft et récupérer les informations propres à une version.
- **Gestion des bibliothèques** : télécharger les fichiers JAR nécessaires et vérifier leur intégrité à l'aide de leur empreinte SHA-1 lorsqu'elle est disponible.
- **Compatibilité des bibliothèques** : interpréter les règles des métadonnées et filtrer les bibliothèques selon le système d'exploitation et certaines variantes d'architecture.
- **Gestion des ressources** : récupérer l'index des ressources, télécharger les fichiers correspondants et vérifier leur intégrité.
- **Préparation du lancement** : construire le classpath, extraire les bibliothèques natives et préparer les arguments Java.
- **Gestion des profils de jeu** : prévoir des configurations adaptées aux différents environnements.
- **Support du modding** : intégrer progressivement un loader et les mods nécessaires au serveur ciblé.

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
- [x] Lecture de l'identifiant de version, de la classe principale et de la version majeure de Java requise.
- [x] Modélisation des métadonnées des bibliothèques et de leurs règles de plateforme.
- [x] Téléchargement des bibliothèques disposant d'un artefact téléchargeable.
- [x] Vérification SHA-1 des fichiers lorsque l'empreinte est fournie.
- [x] Détection des fichiers déjà présents et valides afin d'éviter les téléchargements inutiles.
- [x] Détection des fichiers existants dont l'empreinte est incorrecte et remplacement après vérification d'une nouvelle copie.
- [x] Filtrage des bibliothèques selon les règles du système d'exploitation.
- [x] Filtrage ciblé de certaines variantes natives incompatibles avec l'architecture Windows x64.
- [x] Téléchargement du fichier principal de Minecraft (`client.jar`).
- [x] Préparation du classpath à partir des bibliothèques sélectionnées.
- [x] Extraction des bibliothèques natives dans un répertoire dédié à la version.
- [x] Récupération des métadonnées de l'index des ressources.
- [x] Téléchargement et enregistrement de l'index des ressources.
- [x] Téléchargement des ressources Minecraft à partir de leur hash SHA-1.
- [x] Vérification de la taille et de l'intégrité des ressources téléchargées.
- [x] Réutilisation des ressources déjà présentes et valides.
- [x] Téléchargement simultané de plusieurs ressources avec une limite de concurrence.
- [x] Affichage de la progression des téléchargements dans la console.

### En cours de développement

- [ ] Généralisation et finalisation des règles de compatibilité des bibliothèques.
- [ ] Gestion complète des architectures et des variantes natives.
- [ ] Génération des arguments de lancement à partir des métadonnées officielles.
- [ ] Gestion des variables et arguments spécifiques à Minecraft.
- [ ] Vérification complète de la compatibilité entre la version du jeu et Java.
- [ ] Finalisation du lancement fonctionnel de Minecraft.
- [ ] Gestion des sorties et des erreurs du processus Java.

### Fonctionnalités prévues

- [ ] Gestion des profils et configurations de jeu.
- [ ] Intégration d'un loader de mods adapté au serveur ciblé.
- [ ] Installation, mise à jour et vérification des mods.
- [ ] Synchronisation des fichiers avec la configuration du serveur.
- [ ] Interface graphique.
- [ ] Amélioration du suivi des téléchargements et de la gestion des erreurs.
- [ ] Gestion plus complète des mises à jour et de la réparation des fichiers.

## Version Minecraft ciblée

La première version ciblée pour le développement est **Minecraft Java Edition 1.21.1**.

SCALDIUM récupère les métadonnées officielles de cette version et les utilise pour identifier la classe principale, la version de Java requise et les bibliothèques associées.

Minecraft 1.21.1 requiert **Java 21**.

Le téléchargement du client, des bibliothèques et des ressources a été réalisé. Les fichiers téléchargés sont vérifiés lorsque les informations d'intégrité sont disponibles. Les bibliothèques natives sont également extraites et le classpath est préparé.

La génération complète des arguments de lancement et la validation de l'exécution réelle du jeu restent à finaliser.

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
│   ├── MinecraftVersionMetadata.cs
│   ├── LibraryRuleEvaluator.cs
│   ├── ClasspathBuilder.cs
│   ├── NativeLibraryExtractor.cs
│   ├── AssetIndexMetadata.cs
│   └── AssetManager.cs
└── Game/
    └── GameDirectory.cs
```

Cette arborescence représente l'organisation actuelle du projet. Elle pourra être ajustée au fur et à mesure de l'ajout de nouveaux composants.

### Responsabilités des composants

| Composant | Responsabilité |
|---|---|
| `Program` | Point d'entrée de l'application. |
| `Launcher` | Gère le menu console et coordonne les opérations du launcher. |
| `JavaManager` | Vérifie la disponibilité de Java et identifie son exécutable. |
| `MinecraftVersion` | Représente une version Minecraft. |
| `VersionManager` | Gère les versions disponibles et la version sélectionnée. |
| `LaunchConfiguration` | Regroupe les paramètres de lancement. |
| `LaunchArguments` | Prépare les arguments du processus de lancement. |
| `VersionManifestManager` | Récupère le manifeste et les métadonnées, puis gère le téléchargement du client et des bibliothèques. |
| `MinecraftVersionMetadata` | Représente les informations extraites des métadonnées Minecraft, notamment les bibliothèques et leurs règles. |
| `LibraryRuleEvaluator` | Évalue les règles de compatibilité et certaines variantes d'architecture. |
| `ClasspathBuilder` | Construit le classpath nécessaire au lancement de Minecraft. |
| `NativeLibraryExtractor` | Extrait les bibliothèques natives nécessaires à l'exécution du jeu. |
| `AssetIndexMetadata` | Représente les informations de l'index des ressources Minecraft. |
| `AssetManager` | Télécharge l'index et les ressources, vérifie leur intégrité et gère leur progression. |
| `GameDirectory` | Définit et prépare les répertoires de travail du jeu. |

## Répertoires du jeu

SCALDIUM utilise un répertoire dédié nommé `.scaldium`, situé dans le dossier de données de l'utilisateur.

Sous Windows, le chemin utilisé est :

```text
%AppData%\.scaldium\
```

La structure actuelle comprend :

```text
.sc aldium/
├── versions/
├── libraries/
├── assets/
│   ├── indexes/
│   └── objects/
├── natives/
│   └── 1.21.1/
└── profiles/
```

*Le nom réel du dossier est bien `.scaldium` (sans espace).*

Ces répertoires accueillent :

- `versions/` : les fichiers des différentes versions de Minecraft, notamment le client.
- `libraries/` : les bibliothèques Java nécessaires au jeu.
- `assets/indexes/` : les index décrivant les ressources Minecraft.
- `assets/objects/` : les fichiers de ressources téléchargés et classés par hash.
- `natives/` : les bibliothèques natives extraites pour chaque version.
- `profiles/` : les futures configurations de jeu.

Cette organisation pourra évoluer selon les besoins du lancement, du loader et du serveur ciblé.

## Technologies utilisées

- **C#** pour la logique du launcher.
- **.NET 10** pour l'exécution de l'application.
- **System.Net.Http** pour les requêtes HTTP et les téléchargements.
- **System.Text.Json** pour la désérialisation des métadonnées JSON.
- **System.Diagnostics** pour la détection et l'exécution des processus.
- **System.Security.Cryptography** pour le calcul et la vérification des empreintes SHA-1.
- **System.IO** pour la gestion des fichiers et des répertoires.
- **Programmation asynchrone** (`async` / `await`) pour les opérations réseau et les téléchargements.
- **Task et SemaphoreSlim** pour gérer les téléchargements simultanés.
- **API de métadonnées Minecraft** pour obtenir les informations officielles des versions.

## Lancer le projet

### Prérequis

- Windows pour les fonctionnalités actuelles de recherche du chemin Java via `where.exe` et les tests d'architecture.
- Le SDK .NET 10.
- Java 21 installé et accessible depuis le système pour tester la version Minecraft ciblée.
- Une connexion Internet pour récupérer les métadonnées et télécharger les fichiers nécessaires.

### Exécution

1. Cloner le dépôt.
2. Ouvrir le projet dans Visual Studio ou un environnement compatible avec .NET 10.
3. Vérifier que le SDK .NET 10 est installé.
4. Compiler puis exécuter l'application.
5. Utiliser les options du launcher pour tester la détection de Java, la préparation des répertoires, la récupération des métadonnées et le téléchargement des fichiers Minecraft.

**Important :** le téléchargement et la préparation des fichiers nécessaires à Minecraft 1.21.1 sont opérationnels. Le lancement complet du jeu et la validation de son exécution restent à finaliser.

## Philosophie du projet

SCALDIUM est conçu autour d'une architecture modulaire : chaque composant possède une responsabilité définie afin de faciliter les évolutions, la maintenance et l'ajout de nouvelles fonctionnalités.

Le développement progresse étape par étape, en privilégiant la compréhension du fonctionnement interne d'un launcher Minecraft, la fiabilité des fichiers téléchargés, la séparation des responsabilités et la réutilisation des fichiers déjà présents.

L'objectif final est de construire un launcher fiable, capable de préparer et de lancer une installation Minecraft adaptée à un environnement de jeu spécifique, notamment dans le cadre d'un serveur moddé.

## Licence

Aucune licence n'est définie pour le moment. Une licence pourra être ajoutée lorsque les conditions de distribution du projet auront été déterminées.