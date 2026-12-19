**# SCALDIUM

**SCALDIUM** is a custom Minecraft launcher developed in C# using .NET 10. Its goal is to provide a centralized solution for preparing and launching Minecraft: Java Edition, managing game versions, and eventually simplifying the configuration required to join modded Minecraft servers.

The project is currently under development, but its core functionality is now operational. SCALDIUM can retrieve official Minecraft metadata, download and verify the files required for a game installation, prepare Java libraries, game assets and native libraries, authenticate users through their Microsoft accounts, retrieve Minecraft player profiles, and successfully launch Minecraft.

The initial development target is **Minecraft: Java Edition 1.21.1**, which has been successfully launched and tested with a singleplayer world.

---

## 📋 Project Goals

SCALDIUM aims to provide the following features: 

- **Minecraft Version Management**: Retrieve, select, and prepare different Minecraft versions.
- **Java Detection**: Check Java availability, identify its version, and locate its executable.
- **Directory Management**: Organize game files in a dedicated SCALDIUM directory.
- **Official Metadata Retrieval**: Retrieve the official Minecraft version manifest and version-specific metadata.
- **Library Management**: Download required JAR files and verify their integrity using SHA-1 hashes when available.
- **Library Compatibility**: Evaluate metadata rules and filter libraries according to the operating system and supported architecture variants.
- **Asset Management**: Retrieve asset indexes, download corresponding files, and verify their integrity.
- **Launch Preparation**: Build the classpath, extract native libraries, and generate Java launch arguments from official Minecraft metadata.
- **Microsoft Authentication**: Authenticate users through their personal Microsoft accounts.
- **Xbox Live and XSTS Authentication**: Implement the authentication flow required by Minecraft Services.
- **Minecraft Services Integration**: Obtain Minecraft access tokens and retrieve authenticated player profiles.
- **Player Profile Management**: Manage Minecraft player information, including username, UUID, access token, client ID, and XUID.
- **Game Launching**: Start Minecraft using the generated Java arguments and the prepared game environment.
- **Game Profiles**: Support different game configurations and environments.
- **Modding Support**: Gradually integrate mod loaders and the mods required by targeted servers.

---

## 🚧 Development Status

### ✅ Implemented Features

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
- [x] Filtering incompatible native library variants for Windows x64.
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
- [x] Generating JVM arguments from official Minecraft metadata.
- [x] Generating game arguments from official Minecraft metadata.
- [x] Evaluating conditional argument rules and feature flags.
- [x] Replacing Minecraft launch variables with their corresponding values.
- [x] Detecting unresolved variables before launching the game.
- [x] Microsoft account authentication using Microsoft Authentication Library (MSAL).
- [x] Xbox Live authentication using the Microsoft access token.
- [x] XSTS authentication using the Xbox Live token.
- [x] Retrieving Xbox Live user hashes and XUID information.
- [x] Obtaining authorization for the SCALDIUM application Client ID.
- [x] Minecraft Services authentication using the XSTS credentials.
- [x] Retrieving Minecraft access tokens.
- [x] Retrieving authenticated Minecraft player profiles.
- [x] Integrating authenticated player information into launch arguments.
- [x] Successfully starting the Minecraft Java process.
- [x] Successfully launching Minecraft: Java Edition 1.21.1.
- [x] Successfully entering and playing in a singleplayer world.

### 🔄 In Progress

- [ ] Improving Java process lifecycle management.
- [ ] Managing Minecraft process output and errors more comprehensively.
- [ ] Improving authentication session persistence and token renewal.
- [ ] Improving download error handling and recovery.
- [ ] Expanding compatibility with different Minecraft versions.
- [ ] Supporting additional operating systems and architectures.
- [ ] Improving game configuration and profile management.

### 🔮 Planned Features

- [ ] Game profile and configuration management.
- [ ] Integration of a mod loader suitable for targeted servers.
- [ ] Mod installation, updating, and verification.
- [ ] Synchronization of files with server configurations.
- [ ] Graphical user interface.
- [ ] Improved download monitoring and error handling.
- [ ] More comprehensive update and file repair systems.
- [ ] Secure authentication session persistence.
- [ ] Support for configuring complete modded Minecraft environments.

---

## 🎮 Target Minecraft Version

The initial development target is **Minecraft: Java Edition 1.21.1**.

Minecraft 1.21.1 requires **Java 21**.

SCALDIUM retrieves the official metadata for this version and uses it to identify the main class, required Java version, libraries, assets, and launch arguments.

The launcher currently supports the following preparation and execution steps:

- Downloading and verifying the Minecraft client JAR.
- Downloading and verifying required libraries.
- Filtering libraries according to operating system and architecture rules.
- Extracting native libraries.
- Downloading and verifying Minecraft assets.
- Building the Java classpath.
- Generating JVM and game arguments.
- Replacing the variables defined in Minecraft metadata.
- Starting the Minecraft Java process.

**Minecraft 1.21.1 has been successfully launched and tested.** The player was able to enter a singleplayer world, play, save the world, and exit the game normally.

---

## 🔐 Authentication System

SCALDIUM uses Microsoft Authentication Library (MSAL) to authenticate users through their personal Microsoft accounts.

The authentication process follows these steps:

1. **Microsoft Authentication**: Authenticate the user and obtain a Microsoft access token.
2. **Xbox Live Authentication**: Exchange the Microsoft token for an Xbox Live authentication token and user information.
3. **XSTS Authentication**: Exchange the Xbox Live token for an XSTS token intended for Minecraft Services.
4. **Minecraft Services Authentication**: Exchange the XSTS credentials for a Minecraft access token.
5. **Minecraft Profile Retrieval**: Retrieve the player's Minecraft profile, including their username and UUID.

All authentication stages have been successfully implemented and tested.

The SCALDIUM application Client ID was reviewed and added to Mojang's application allowlist, allowing the Minecraft Services authentication request to succeed.

The launcher also retrieves the player's XUID through an additional Xbox authentication request.

> [!IMPORTANT]
> Access tokens are sensitive credentials and must never be displayed in the console, committed to the repository, or shared publicly.

---

## 🏗️ Project Architecture

The project follows a modular structure, separating the responsibilities of each launcher component.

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
│   ├── MinecraftAuthenticator.cs
│   └── MinecraftProfileManager.cs
└── Game/
    └── GameDirectory.cs
```

This structure represents the current organization of the project and may evolve as additional components are introduced.

### Component Responsibilities

| Component | Responsibility |
|:---|:---|
| `Program` | Application entry point. |
| `Launcher` | Manages the console menu and coordinates launcher operations. |
| `JavaManager` | Checks Java availability and locates its executable. |
| `MinecraftVersion` | Represents a Minecraft version. |
| `VersionManager` | Manages available versions and the selected version. |
| `LaunchConfiguration` | Stores game launch configuration parameters. |
| `LaunchArguments` | Generates the JVM and game arguments required to start Minecraft. |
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
| `MinecraftProfileManager` | Retrieves the authenticated player's Minecraft profile. |

---

## 📁 Game Directories

SCALDIUM uses a dedicated directory named `.scaldium`, located in the user's application data directory.

On Windows, the path is:

```text
%AppData%\.scaldium\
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
- `profiles/`: Reserved for future game configurations and profiles.

This structure may evolve according to the requirements of game launching, mod loaders, and targeted servers.

---

## 🛠️ Technologies Used

- **C#** for launcher logic.
- **.NET 10** as the application runtime and development framework.
- **System.Net.Http** for HTTP requests and downloads.
- **System.Text.Json** for JSON metadata serialization and deserialization.
- **Microsoft.Identity.Client (MSAL)** for Microsoft account authentication.
- **System.Diagnostics** for Java process detection and execution.
- **System.Security.Cryptography** for SHA-1 hash calculation and verification.
- **System.IO** for file and directory management.
- **Asynchronous Programming** (`async` / `await`) for network operations and downloads.
- **Task and SemaphoreSlim** for managing concurrent downloads.
- **Minecraft Metadata API** for retrieving official version information.
- **Xbox Live and XSTS APIs** for the authentication process.
- **Minecraft Services API** for Minecraft authentication and player profile retrieval.

---

## 🚀 Getting Started

### Requirements

- Windows for the currently implemented Java executable discovery and architecture detection features.
- .NET 10 SDK.
- Java 21 installed and accessible from the system to run the targeted Minecraft version.
- An Internet connection to retrieve metadata, authenticate users, and download required Minecraft files.
- A valid Minecraft: Java Edition account for authenticated game access.

### Running the Project

1. Clone the repository.
2. Open the project in Visual Studio or another .NET 10-compatible development environment.
3. Make sure the .NET 10 SDK is installed.
4. Make sure Java 21 is installed.
5. Build and run the application.
6. Use the launcher menu to test Java detection, directory preparation, metadata retrieval, and Minecraft file downloads.
7. Use the Microsoft authentication option to authenticate your account and retrieve your Minecraft profile.
8. Launch Minecraft 1.21.1 through SCALDIUM.

> [!NOTE]
> Minecraft 1.21.1 downloading, preparation, Microsoft authentication, Minecraft profile retrieval, and the actual game launch process have all been successfully tested.

---

## 💡 Project Philosophy

SCALDIUM is designed around a modular architecture. Each component has a clearly defined responsibility to make future development, maintenance, and feature integration easier.

Development progresses incrementally, prioritizing an understanding of how Minecraft launchers work internally, reliable file downloads, secure authentication, separation of responsibilities, and reuse of existing files.

The ultimate goal is to build a reliable launcher capable of preparing and launching Minecraft installations tailored to specific gaming environments, particularly modded multiplayer servers.

---

## 📜 License

No license has been defined yet. A license may be added once the project's distribution terms have been determined.**