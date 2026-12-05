# SCALDIUM

**SCALDIUM** is a custom Minecraft launcher developed in C# using .NET 10. Its goal is to provide a centralized solution for preparing and launching Minecraft: Java Edition, managing game versions, and eventually simplifying the configuration required to join modded Minecraft servers.

The project is currently under development. It can already retrieve official Minecraft metadata, download and verify the files required for a game installation, prepare Java libraries, game assets, and native libraries.

Development is currently focused on completing the game launch process and implementing Microsoft account authentication and Minecraft profile management.

## Project Goals

SCALDIUM aims to provide the following features:

- **Minecraft Version Management**: Retrieve, select, and prepare different Minecraft versions.
- **Java Detection**: Check Java availability, identify its version, and locate its executable.
- **Directory Management**: Organize game files in a dedicated SCALDIUM directory.
- **Official Metadata Retrieval**: Retrieve the official Minecraft version manifest and version-specific metadata.
- **Library Management**: Download required JAR files and verify their integrity using SHA-1 hashes when available.
- **Library Compatibility**: Evaluate metadata rules and filter libraries according to the operating system and supported architecture variants.
- **Asset Management**: Retrieve asset indexes, download corresponding files, and verify their integrity.
- **Launch Preparation**: Build the classpath, extract native libraries, and prepare Java launch arguments.
- **Microsoft Authentication**: Authenticate users through their personal Microsoft accounts.
- **Xbox Live and XSTS Authentication**: Implement the authentication flow required by Minecraft Services.
- **Player Profile Management**: Retrieve and manage Minecraft player information.
- **Game Profiles**: Support different game configurations and environments.
- **Modding Support**: Gradually integrate mod loaders and the mods required by targeted servers.

## Development Status

### Implemented Features

- [x] Initial launcher structure in C#.
- [x] Console menu for navigating launcher options.
- [x] Listing available Minecraft versions.
- [x] Selecting and storing the selected Minecraft version.
- [x] Java detection and version retrieval.
- [x] Locating the Java executable on Windows.
- [x] Creating SCALDIUM working directories.
- [x] HTTP requests to the official Minecraft version manifest.
- [x] Searching for specific Minecraft versions in the manifest.
- [x] Downloading version-specific metadata.
- [x] Reading version IDs, main classes, and required Java versions.
- [x] Modeling Minecraft library metadata and platform rules.
- [x] Downloading libraries with available downloadable artifacts.
- [x] SHA-1 verification when hashes are provided.
- [x] Detecting existing valid files to avoid unnecessary downloads.
- [x] Detecting corrupted files and replacing them after downloading a verified copy.
- [x] Filtering libraries according to operating system rules.
- [x] Filtering certain incompatible native library variants for Windows x64.
- [x] Downloading the main Minecraft client JAR.
- [x] Building the classpath from selected libraries.
- [x] Extracting native libraries into version-specific directories.
- [x] Retrieving Minecraft asset index metadata.
- [x] Downloading and storing asset indexes.
- [x] Downloading Minecraft assets using their SHA-1 hashes.
- [x] Verifying downloaded asset sizes and integrity.
- [x] Reusing existing valid assets.
- [x] Downloading multiple assets simultaneously with concurrency limits.
- [x] Displaying download progress in the console.
- [x] Microsoft account authentication using Microsoft Authentication Library (MSAL).
- [x] Xbox Live authentication using the Microsoft access token.
- [x] XSTS authentication using the Xbox Live token.
- [x] Retrieving Xbox Live authentication tokens and user hashes.

### In Progress

- [ ] Minecraft Services authentication using the XSTS token.
- [ ] Obtaining authorization for the SCALDIUM application Client ID.
- [ ] Retrieving the authenticated Minecraft player profile.
- [ ] Verifying Minecraft: Java Edition ownership.
- [ ] Integrating authenticated player information into the launcher.
- [ ] Completing Minecraft library compatibility rules.
- [ ] Supporting all relevant architectures and native library variants.
- [ ] Generating launch arguments from official Minecraft metadata.
- [ ] Handling Minecraft-specific variables and arguments.
- [ ] Fully validating compatibility between Minecraft versions and Java.
- [ ] Completing the actual Minecraft launch process.
- [ ] Managing Java process output and errors.

### Planned Features

- [ ] Game profile and configuration management.
- [ ] Integration of a mod loader suitable for the targeted server.
- [ ] Mod installation, updating, and verification.
- [ ] Synchronization of files with server configurations.
- [ ] Graphical user interface.
- [ ] Improved download monitoring and error handling.
- [ ] More comprehensive update and file repair systems.
- [ ] Secure authentication session persistence.

## Target Minecraft Version

The initial development target is **Minecraft: Java Edition 1.21.1**.

SCALDIUM retrieves the official metadata for this version and uses it to identify the main class, required Java version, and associated libraries.

Minecraft 1.21.1 requires **Java 21**.

The client JAR, libraries, and assets can already be downloaded and prepared. Downloaded files are verified whenever integrity information is available. Native libraries are also extracted, and the classpath is prepared.

The complete generation of launch arguments and validation of the actual game execution are still in progress.

## Authentication System

SCALDIUM uses Microsoft Authentication Library (MSAL) to authenticate users through their personal Microsoft accounts.

The authentication process is designed around the following sequence:

1. **Microsoft Authentication**: Authenticate the user and obtain a Microsoft access token.
2. **Xbox Live Authentication**: Exchange the Microsoft token for an Xbox Live authentication token.
3. **XSTS Authentication**: Exchange the Xbox Live token for an XSTS token intended for Minecraft Services.
4. **Minecraft Services Authentication**: Exchange the XSTS credentials for a Minecraft access token.
5. **Minecraft Profile Retrieval**: Retrieve the player's Minecraft profile and verify game ownership.

The first three authentication stages have been implemented and successfully tested.

Minecraft Services currently rejects the application's Client ID with an `Invalid app registration` HTTP 403 response. Authorization for the application is being pursued.

Access tokens are sensitive credentials and must never be displayed in the console or committed to the repository.

## Project Architecture

The project follows a modular structure, progressively separating the responsibilities of each launcher component.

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
│   ├── AssetManager.cs
│   ├── MinecraftArgumentsMetadata.cs
│   ├── MinecraftArgumentRule.cs
│   └── MinecraftArgumentRuleEvaluator.cs
├── Player/
│   ├── PlayerProfile.cs
│   ├── OfflinePlayerUUID.cs
│   ├── MicrosoftAuthenticator.cs
│   ├── XboxAuthenticator.cs
│   ├── XstsAuthenticator.cs
│   └── MinecraftAuthenticator.cs
└── Game/
    └── GameDirectory.cs
```

This structure represents the current organization of the project and may evolve as additional components are introduced.

### Component Responsibilities

| Component | Responsibility |
|---|---|
| `Program` | Application entry point. |
| `Launcher` | Manages the console menu and coordinates launcher operations. |
| `JavaManager` | Checks Java availability and locates its executable. |
| `MinecraftVersion` | Represents a Minecraft version. |
| `VersionManager` | Manages available versions and the selected version. |
| `LaunchConfiguration` | Stores game launch configuration parameters. |
| `LaunchArguments` | Prepares the arguments required to start Minecraft. |
| `VersionManifestManager` | Retrieves the version manifest and metadata, and manages client and library downloads. |
| `MinecraftVersionMetadata` | Represents Minecraft version metadata, including libraries and compatibility rules. |
| `LibraryRuleEvaluator` | Evaluates library compatibility rules and architecture variants. |
| `ClasspathBuilder` | Builds the classpath required to launch Minecraft. |
| `NativeLibraryExtractor` | Extracts native libraries required by the game. |
| `AssetIndexMetadata` | Represents Minecraft asset index information. |
| `AssetManager` | Downloads asset indexes and assets, verifies integrity, and manages download progress. |
| `GameDirectory` | Defines and prepares the game's working directories. |
| `PlayerProfile` | Represents a Minecraft player profile. |
| `OfflinePlayerUUID` | Generates deterministic UUIDs for offline player profiles. |
| `MicrosoftAuthenticator` | Handles Microsoft account authentication through MSAL. |
| `XboxAuthenticator` | Handles Xbox Live authentication. |
| `XstsAuthenticator` | Handles Xbox Secure Token Service authentication. |
| `MinecraftAuthenticator` | Handles authentication requests to Minecraft Services. |

## Game Directories

SCALDIUM uses a dedicated directory named `.scaldium`, located in the user's application data directory.

On Windows, the path is:

```text
%AppData%\\.scaldium\\
```

The current directory structure includes:

```text
.scaldium/
├── versions/
├── libraries/
├── assets/
│   ├── indexes/
│   └── objects/
├── natives/
│   └── 1.21.1/
└── profiles/
```

These directories are used for:

- `versions/`: Minecraft version files, including the game client.
- `libraries/`: Java libraries required by Minecraft.
- `assets/indexes/`: Index files describing Minecraft assets.
- `assets/objects/`: Downloaded assets organized by their hashes.
- `natives/`: Extracted native libraries for each game version.
- `profiles/`: Future game configurations and profiles.

This structure may evolve according to the requirements of game launching, mod loaders, and targeted servers.

## Technologies Used

- **C#** for launcher logic.
- **.NET 10** as the application runtime and development framework.
- **System.Net.Http** for HTTP requests and downloads.
- **System.Text.Json** for JSON metadata serialization and deserialization.
- **Microsoft.Identity.Client (MSAL)** for Microsoft account authentication.
- **System.Diagnostics** for process detection and execution.
- **System.Security.Cryptography** for SHA-1 hash calculation and verification.
- **System.IO** for file and directory management.
- **Asynchronous Programming** (`async` / `await`) for network operations and downloads.
- **Task and SemaphoreSlim** for managing concurrent downloads.
- **Minecraft Metadata API** for retrieving official version information.
- **Xbox Live and XSTS APIs** for the authentication process.

## Getting Started

### Requirements

- Windows for the currently implemented Java executable discovery and architecture detection features.
- .NET 10 SDK.
- Java 21 installed and accessible from the system to test the targeted Minecraft version.
- An Internet connection to retrieve metadata and download required Minecraft files.

### Running the Project

1. Clone the repository.
2. Open the project in Visual Studio or another .NET 10-compatible development environment.
3. Make sure the .NET 10 SDK is installed.
4. Build and run the application.
5. Use the launcher menu to test Java detection, directory preparation, metadata retrieval, and Minecraft file downloads.
6. Use the Microsoft authentication option to test the implemented Microsoft, Xbox Live, and XSTS authentication stages.

**Important:** Minecraft 1.21.1 file downloading and preparation are operational. Microsoft, Xbox Live, and XSTS authentication have also been successfully tested. Minecraft Services authentication and the complete game launch process are still under development.

## Project Philosophy

SCALDIUM is designed around a modular architecture. Each component has a clearly defined responsibility to make future development, maintenance, and feature integration easier.

Development progresses incrementally, prioritizing an understanding of how Minecraft launchers work internally, reliable file downloads, separation of responsibilities, and reuse of existing files.

The ultimate goal is to build a reliable launcher capable of preparing and launching Minecraft installations tailored to specific gaming environments, particularly modded multiplayer servers.

## License

No license has been defined yet. A license may be added once the project's distribution terms have been determined.