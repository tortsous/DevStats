<div align="center">

# TORTTRACK-Public

### DevStats

**Your development activity. Automatically tracked. Displayed on Discord.**

*Your track is in safe hands.*

![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=flat-square&logo=windows)
![CSharp](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=flat-square&logo=csharp)
![Discord](https://img.shields.io/badge/Discord-Rich%20Presence-5865F2?style=flat-square&logo=discord)
![Applications](https://img.shields.io/badge/Supported%20Applications-42-8A2BE2?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

</div>

---

# Overview

**TORTTRACK-Public** is a lightweight, standalone Windows application written in C# that automatically detects the development and creative software currently occupying the foreground and synchronizes its activity with your Discord profile using Discord Rich Presence.

It supports a predefined collection of 42 applications across six professional categories:

- Software Development & Programming
- Game Development
- 3D Design & Modeling
- Graphic & UI Design
- Video Editing & Visual Effects
- Audio Production & Music

TORTTRACK identifies the active application through Windows process information and retrieves available project or file information from its window title.

Visual Studio additionally has dedicated integration through the COM/OLE interface and EnvDTE.

The detected information is displayed on Discord, allowing others to see what application you are currently working in and which project or file is associated with your activity.

TORTTRACK does not require you to manually switch your Discord status whenever you change applications.

---

# Core Features

| Feature | Description |
|:---|:---|
| Automatic Application Detection | Recognizes supported applications through Windows process names. |
| Foreground Monitoring | Monitors the application currently occupying the foreground. |
| Project Detection | Extracts available project and file names from window titles. |
| Visual Studio Integration | Uses COM/OLE and EnvDTE for dedicated project and solution detection. |
| Application Categorization | Organizes supported applications into six categories. |
| Discord Rich Presence | Automatically synchronizes detected activity with Discord. |
| Custom Application Identity | Uses the Discord Application configured through the Developer Portal. |
| Application Art Assets | Displays application-specific Discord images through LargeImageKey. |
| Session Timer | Displays elapsed time since the Discord session started. |
| Custom Discord Buttons | Supports configurable Rich Presence profile buttons. |
| Built-in Terminal Updater | Replaces the running executable with a newer executable. |
| Portable Deployment | Supports self-contained, single-file Windows executable publishing. |

---

# How It Works

TORTTRACK uses a straightforward detection and synchronization pipeline.

```text
             WINDOWS ENVIRONMENT
                     |
                     v
          FOREGROUND WINDOW DETECTION
                     |
                     v
            WINDOWS PROCESS LOOKUP
                     |
                     v
           APPLICATION REGISTRY
                     |
                     v
             PROJECT DETECTION
                     |
          +----------+----------+
          |                     |
          v                     v
     VISUAL STUDIO          OTHER APPS
       COM / DTE           WINDOW TITLE
          |                     |
          +----------+----------+
                     |
                     v
             ACTIVITY BUILDER
                     |
                     v
            DISCORD RICH PRESENCE
                     |
                     v
               DISCORD PROFILE
```

### Detection Cycle

1. TORTTRACK retrieves the currently active foreground window.
2. It identifies the Windows process associated with that window.
3. The process name is compared against the predefined application registry.
4. If a supported application is found, its window title is retrieved.
5. ProjectDetector attempts to extract available project or file information.
6. The detected application, category, project, and image key are used to construct Discord Rich Presence.
7. The monitoring cycle repeats approximately every second.

If no supported application is detected, the existing Rich Presence is cleared.

---

# Supported Applications

TORTTRACK currently includes **42 predefined application entries across 6 categories**.

Each entry contains:

- Application display name.
- Windows process name.
- Application category.
- Discord Rich Presence image key.

Application recognition and project detection are separate operations.

The process name identifies the application, while the window title provides information used for project identification.

## 1. Software Development & Programming

**21 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| Visual Studio | `devenv` | `visualstudio` |
| Visual Studio Code | `Code` | `vscode` |
| VS Code Insiders | `Code - Insiders` | `vscode` |
| JetBrains Rider | `rider64` | `rider` |
| IntelliJ IDEA | `idea64` | `intellij` |
| PyCharm | `pycharm64` | `pycharm` |
| WebStorm | `webstorm64` | `webstorm` |
| PhpStorm | `phpstorm64` | `phpstorm` |
| CLion | `clion64` | `clion` |
| GoLand | `goland64` | `goland` |
| RubyMine | `rubymine64` | `rubymine` |
| DataGrip | `datagrip64` | `datagrip` |
| Android Studio | `studio64` | `androidstudio` |
| Eclipse | `eclipse` | `eclipse` |
| NetBeans | `netbeans` | `netbeans` |
| Zed | `zed` | `zed` |
| Sublime Text | `sublime_text` | `sublime` |
| Notepad++ | `notepad++` | `notepad` |
| Cursor | `Cursor` | `cursor` |
| Windsurf | `Windsurf` | `windsurf` |
| VSCodium | `VSCodium` | `vscodium` |

### Supported Development Workflows

TORTTRACK can display activity associated with projects involving:

- C#
- .NET
- C and C++
- Java
- Kotlin
- Python
- JavaScript
- TypeScript
- PHP
- Ruby
- Go
- Rust
- HTML and CSS
- SQL
- Backend Development
- Frontend Development
- Web Applications
- Desktop Applications
- Mobile Applications

**Important:** These are examples of development technologies supported by the listed environments. TORTTRACK does not inspect source code or automatically identify the programming language.

### Visual Studio Integration

Visual Studio is handled separately through the `EnvDTE` COM API.

The application attempts to retrieve:

1. The currently active Visual Studio project.
2. The opened solution name as a fallback.
3. An `Unknown Project` fallback when project information cannot be retrieved.

Configured COM identifier:

```text
VisualStudio.DTE.18.0
```

This integration allows TORTTRACK to obtain project information directly from Visual Studio instead of relying exclusively on its window title.

---

## 2. Game Development

**5 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| Roblox Studio | `RobloxStudioBeta` | `roblox` |
| Unity | `Unity` | `unity` |
| Unreal Engine | `UnrealEditor` | `unreal` |
| Godot | `Godot` | `godot` |
| GameMaker | `GameMaker` | `gamemaker` |

### Supported Game Development Workflows

**Roblox Studio**

- Roblox Experiences.
- Multiplayer Games.
- Luau Scripting.
- Game Maps.
- Weapon Systems.
- Character Systems.
- Gameplay Mechanics.
- User Interfaces.

**Unity**

- 2D and 3D Games.
- Mobile Games.
- VR / AR Projects.
- Simulators.
- Game Prototypes.

**Unreal Engine**

- Unreal Engine Projects.
- C++ Development.
- Blueprint Projects.
- 3D Games.
- Architectural Visualization.

**Godot**

- 2D Projects.
- 3D Projects.
- GDScript.
- C# Projects.

**GameMaker**

- 2D Games.
- GML Projects.
- Game Prototypes.

Project identification depends on the information exposed by the application's window title.

TORTTRACK does not directly inspect game engine internals, scenes, scripts, or project files.

---

## 3. 3D Design & Modeling

**5 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| Blender | `blender` | `blender` |
| Autodesk Maya | `maya` | `maya` |
| 3ds Max | `3dsmax` | `3dsmax` |
| Cinema 4D | `Cinema 4D` | `cinema4d` |
| ZBrush | `ZBrush` | `zbrush` |

### Supported Workflows

- 3D Modeling.
- Low Poly Modeling.
- High Poly Modeling.
- Digital Sculpting.
- Texturing.
- Retopology.
- 3D Animation.
- Rendering.
- Scene Creation.
- Character Modeling.
- Environment Modeling.
- Game Asset Creation.
- Architectural Visualization.

Example window title:

```text
Character.blend - Blender
```

Possible Discord activity:

```text
Developing in Blender
Working on: Character
```

The actual extracted name depends on the window title format and the available parsing rules.

---

## 4. Graphic & UI Design

**3 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| Adobe Photoshop | `Photoshop` | `photoshop` |
| Adobe Illustrator | `Illustrator` | `illustrator` |
| Figma | `Figma` | `figma` |

### Supported Workflows

- UI/UX Design.
- Web Design.
- Graphic Design.
- Digital Illustration.
- Logo Creation.
- Banner Design.
- Icon Design.
- Photo Editing.
- Interface Design.
- Game UI Design.
- Branding.
- Digital Artwork.

Example:

```text
MainMenu.psd - Photoshop
```

Possible activity:

```text
Developing in Photoshop
Working on: MainMenu
```

---

## 5. Video Editing & Visual Effects

**3 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| Adobe Premiere Pro | `Adobe Premiere Pro` | `premiere` |
| Adobe After Effects | `AfterFX` | `aftereffects` |
| DaVinci Resolve | `Resolve` | `davinci` |

### Supported Workflows

- Video Editing.
- Motion Graphics.
- Visual Effects.
- Compositing.
- Color Grading.
- Video Production.
- Cinematic Editing.
- Intro Creation.
- Text Animation.
- Content Creation.
- Advertising Videos.
- Promotional Videos.

Example:

```text
Trailer.aep - After Effects
```

Possible activity:

```text
Developing in After Effects
Working on: Trailer
```

---

## 6. Audio Production & Music

**5 applications**

| Application | Process Name | Discord Asset Key |
|:---|:---|:---|
| FL Studio | `FL64` | `flstudio` |
| Ableton Live | `Ableton Live` | `ableton` |
| REAPER | `reaper` | `reaper` |
| Cubase | `Cubase` | `cubase` |
| Audacity | `audacity` | `audacity` |

### Supported Workflows

- Music Production.
- Beatmaking.
- Audio Recording.
- Audio Mixing.
- Mastering.
- Sound Design.
- MIDI Production.
- Voice Processing.
- Podcast Production.
- Game Audio.
- Sound Effects.
- Audio Editing.

Example:

```text
MyTrack.flp - FL Studio
```

Possible activity:

```text
Developing in FL Studio
Working on: MyTrack
```

---

# Project Detection Architecture

TORTTRACK separates application recognition from project identification.

It currently uses three project detection approaches.

## 1. Direct COM/API Detection

Used specifically for Visual Studio.

TORTTRACK communicates with the active Visual Studio instance through COM/OLE and EnvDTE.

It attempts to retrieve the active project name and falls back to the solution filename.

This approach provides more direct project information than ordinary window title parsing.

## 2. Window Title Parsing

Used for the other supported applications.

TORTTRACK retrieves the active window title using Windows API functions and processes the available text.

The current implementation uses predefined application suffixes and prefixes.

Examples:

| Window Title | Extracted Name |
|:---|:---|
| `Program.cs - Visual Studio Code` | `Program` |
| `MyGame - Unity` | `MyGame` |
| `Character.blend - Blender` | `Character` |
| `MainMenu.psd - Photoshop` | `MainMenu` |
| `Trailer.aep - After Effects` | `Trailer` |

Extraction is dependent on the actual window title and the parsing rules implemented for each application.

Not every application has a dedicated title format.

## 3. Application Name Fallback

When no usable workspace or project information is available, TORTTRACK falls back to the detected application name.

Example:

```text
Developing in Blender
Working on: Blender
```

This ensures that supported applications can still be represented even when project information is unavailable.

---

# Discord Rich Presence

Discord Rich Presence is the primary output of TORTTRACK.

The application automatically updates your Discord profile based on the detected foreground application.

## Displayed Information

| Discord Field | TORTTRACK Value |
|:---|:---|
| Details | `Developing in {ApplicationName}` |
| State | `Working on: {ProjectName}` |
| Start Timestamp | Application session start |
| Large Image | Application-specific image key |
| Large Image Text | Application name and TORTTRACK |
| Buttons | Configured external links |

### Example Activity

```text
Developing in Visual Studio

Working on: DevStats

[Visual Studio Icon]

[MY ACHIEVEMENTS]
```

The displayed information changes automatically when another supported application becomes active.

When no supported application is detected, the previous Rich Presence is cleared.

## Session Timer

TORTTRACK initializes its session timestamp when the Discord Rich Presence client starts.

The timestamp is reused when the active application changes.

Therefore, the displayed elapsed time represents the current TORTTRACK Discord session, not the time spent working in an individual application or project.

---

# Discord Developer Portal (DDP)

TORTTRACK uses a Discord Application configured through the **Discord Developer Portal (DDP)**.

The Discord Application ID connects TORTTRACK to your chosen Discord Application.

This allows you to customize the identity and appearance of your Rich Presence independently of the core application source code.

## DDP-Managed Configuration

| Element | Configuration Source |
|:---|:---|
| Discord Application Name | DDP |
| Discord Application Avatar | DDP |
| Application Description | DDP |
| Application ID | DDP |
| Rich Presence Art Assets | DDP |
| Additional Application Settings | DDP |

## TORTTRACK-Managed Configuration

| Element | Configuration Source |
|:---|:---|
| Detected Application Name | TORTTRACK |
| Detected Project Name | TORTTRACK |
| Activity Details | TORTTRACK |
| Activity State | TORTTRACK |
| Session Timestamp | TORTTRACK |
| Large Image Key Selection | TORTTRACK |
| Rich Presence Buttons | TORTTRACK |

### Application Name and Avatar

The Discord Application name and main avatar are configured in the Discord Developer Portal.

They are not hardcoded into TORTTRACK's activity generation logic.

### Rich Presence Art Assets

TORTTRACK selects application images through the `LargeImageKey` property.

For example:

```csharp
Assets = new Assets
{
    LargeImageKey = imageKey,
    LargeImageText = $"{applicationName} | TORTTRACK"
}
```

The image key is defined in the application registry.

To display an image, its corresponding asset must exist in the Discord Application's Rich Presence Art Assets.

Example asset names:

```text
visualstudio
vscode
roblox
unity
blender
photoshop
premiere
flstudio
```

Asset names must match the configured keys.

Recommended image dimensions:

- 512 × 512 PNG.
- 1024 × 1024 PNG.

### Application ID Configuration

Open:

```text
DevStats/Program.cs
```

Find:

```csharp
private const string ApplicationId = "YOUR DDP APPLICATION ID";
```

Replace the placeholder with your Discord Application ID.

The Application ID determines which Discord Application TORTTRACK uses.

**Default Application Name:** `TORTTRACK`

If you use the original configured Discord Application, you do not need to create another one.

---

# Custom Discord Buttons

TORTTRACK supports custom Rich Presence buttons.

The current implementation includes a GitHub profile button.

Example:

```csharp
Buttons = new DiscordRPC.Button[]
{
    new DiscordRPC.Button
    {
        Label = "MY ACHIEVEMENTS",
        Url = "https://github.com/tortsous"
    }
}
```

You can customize:

- Button label.
- Destination URL.
- Button configuration.

Discord controls how Rich Presence buttons are displayed to other users.

---

# Supported Detection Capabilities

| Capability | Support |
|:---|:---:|
| Active foreground window detection | Yes |
| Windows process identification | Yes |
| Predefined application recognition | Yes |
| Window title retrieval | Yes |
| Project name extraction | Yes, when available |
| File name extraction | Yes, when available |
| Visual Studio COM integration | Yes |
| Solution name fallback | Yes |
| Application categorization | Yes |
| Discord Rich Presence | Yes |
| Custom Discord Application identity | Yes |
| Application-specific image keys | Yes |
| Session timestamp | Yes |
| Custom Discord buttons | Yes |
| Standalone executable publishing | Yes |
| Built-in executable updater | Yes |
| Automatic programming language detection | No |
| Source code analysis | No |
| Git branch detection | No |
| Git commit tracking | No |
| Lines-of-code statistics | No |
| Open editor tab tracking | No |
| Dependency analysis | No |
| Automatic task recognition | No |
| Simultaneous foreground-independent tracking | No |

---

# Unsupported Applications

TORTTRACK currently uses a predefined application registry.

Software that is not included in the registry is not guaranteed to be recognized as an individual application.

The following applications are not currently included.

## Development & Programming

| Application | Status |
|:---|:---|
| Xcode | Not included |
| Qt Creator | Not included |
| Arduino IDE | Not included |
| Emacs | Not included |
| Vim / Neovim | Not included |
| Geany | Not included |
| Brackets | Not included |
| Lite XL | Not included |

## Game Development

| Application | Status |
|:---|:---|
| RPG Maker | Not included |
| Construct 3 | Not included |
| CryEngine | Not included |
| Open 3D Engine | Not included |
| Stride Engine | Not included |
| Defold | Not included |
| Ren'Py | Not included |
| GDevelop | Not included |

## 3D Design & Modeling

| Application | Status |
|:---|:---|
| SketchUp | Not included |
| Houdini | Not included |
| Marmoset Toolbag | Not included |
| Substance 3D Painter | Not included |
| Substance 3D Designer | Not included |
| Marvelous Designer | Not included |
| Fusion 360 | Not included |
| SolidWorks | Not included |
| FreeCAD | Not included |

## Graphic & UI Design

| Application | Status |
|:---|:---|
| Krita | Not included |
| GIMP | Not included |
| Affinity Photo | Not included |
| Affinity Designer | Not included |
| CorelDRAW | Not included |
| Paint.NET | Not included |
| Inkscape | Not included |
| Canva | Not included |

## Video Editing & Visual Effects

| Application | Status |
|:---|:---|
| CapCut | Not included |
| VEGAS Pro | Not included |
| Final Cut Pro | Not included |
| Shotcut | Not included |
| Kdenlive | Not included |
| Filmora | Not included |
| OBS Studio | Not included |

## Audio Production

| Application | Status |
|:---|:---|
| Studio One | Not included |
| Pro Tools | Not included |
| Logic Pro | Not included |
| Bitwig Studio | Not included |
| LMMS | Not included |
| Sound Forge | Not included |
| Adobe Audition | Not included |

**Note:** Not included does not necessarily mean technically incompatible.

Additional applications can potentially be integrated by adding their Windows process names, detection rules, application categories, and Discord asset mappings.

---

# Limitations

TORTTRACK is an application activity tracker with Discord Rich Presence integration.

It is not a source code analyzer or a complete development analytics platform.

## Windows Only

The current implementation relies on Windows-specific functionality, including:

- `user32.dll`
- Windows foreground window APIs.
- Windows process identification.
- COM/OLE integration.

Linux and macOS are not supported by the current implementation.

## Foreground Application Only

TORTTRACK monitors the application currently occupying the foreground.

It does not automatically track every application running in the background.

## Project Detection Depends on Window Titles

Most supported applications provide project information through their window titles.

If an application does not expose useful project information, TORTTRACK may display only its application name.

## Visual Studio COM Dependency

Visual Studio project detection relies on the configured COM identifier:

```text
VisualStudio.DTE.18.0
```

The integration may fail if the expected COM registration is unavailable or the active Visual Studio instance cannot be accessed.

## No Source Code Inspection

TORTTRACK does not read, upload, or analyze source code.

It cannot determine exactly what functionality you are implementing or which programming language you are currently using.

## Browser-Based Applications

Browser-based development environments are not independently recognized through the current predefined process registry.

For example, an online IDE opened inside Chrome may result in Chrome being detected instead, which is not a supported application entry.

## Application Recognition Is Predefined

Only applications present in `ApplicationRegistry` are recognized.

Additional applications require changes to the application registry and potentially the project detection rules.

---

# Installation

## Regular Users

No programming knowledge or development environment is required.

1. Download the latest release archive from GitHub Releases.
2. Extract the ZIP archive.
3. Start the Discord Desktop Client.
4. Run `TORTTRACK.Public.exe`.

TORTTRACK will automatically initialize Discord Rich Presence and begin monitoring supported applications.

**Requirements:**

- Windows 10 or Windows 11.
- Windows x64 executable.
- Discord Desktop Client.

---

# Building From Source

## Requirements

- Windows 10 / Windows 11.
- .NET 10 SDK.
- Visual Studio or another compatible C# development environment.
- Discord Desktop Client.
- Source repository.

## Project Structure

```text
TORTTRACK-Public/
│
├── Devstats.slnx
├── README.md
│
└── DevStats/
    ├── Program.cs
    └── TORTTRACK.Public.csproj
```

## Configure Application ID

Open:

```text
DevStats/Program.cs
```

Locate:

```csharp
private const string ApplicationId = "YOUR DDP APPLICATION ID";
```

Replace the placeholder with your Discord Application ID.

## Build

Open a terminal in the repository root:

```powershell
dotnet restore
dotnet build -c Release
```

## Publish Standalone Executable

To publish a self-contained Windows x64 executable:

```powershell
dotnet publish ".\DevStats\TORTTRACK.Public.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:AssemblyName=TORTTRACK.Public -o ".\TORTTRACK.Public"
```

The output directory:

```text
TORTTRACK.Public/
└── TORTTRACK.Public.exe
```

The executable includes the .NET runtime and does not require a separate .NET Runtime installation on the target Windows x64 machine.

---

# Controls

| Key / Argument | Action |
|:---|:---|
| `ESC` | Clears Discord Rich Presence and exits TORTTRACK. |
| `U` | Starts the built-in TerminalUpdater. |
| `update` | Starts the updater through a command-line argument. |

## Exit

Press `ESC` in the console window.

TORTTRACK clears the current Discord Rich Presence and closes the Discord RPC connection.

## Update

Press `U` to start the built-in updater.

Alternatively:

```powershell
TORTTRACK.Public.exe update
```

You can also specify a custom update source:

```powershell
TORTTRACK.Public.exe update "C:\Updates"
```

The updater accepts either:

- A directory containing executable files.
- A direct path to an executable file.

When a directory is provided, it selects the executable with the latest modification date.

---

# Built-in TerminalUpdater

TORTTRACK includes a built-in executable replacement mechanism.

The updater searches for a replacement executable and prepares a temporary copy before replacing the currently running application.

Because Windows does not allow a running executable to replace itself directly, the updater uses a temporary batch file.

### Default Directory Structure

```text
TORTTRACK-Public/
│
├── TORTTRACK.Public.exe
│
└── new/
    └── TORTTRACK.Public.exe
```

### Update Process

1. The updater searches the configured directory.
2. It locates a replacement `.exe`.
3. The replacement executable is copied to a temporary location.
4. A temporary batch file is created.
5. TORTTRACK exits.
6. The batch file waits briefly for the original process to release its executable.
7. The new executable replaces the original.
8. The updated application starts automatically.
9. The temporary batch file deletes itself.

**Important:** The current updater does not download updates from GitHub automatically and does not verify executable signatures or version numbers.

A replacement executable must already be available locally.

---

# Compatibility Summary

| Category | Applications |
|:---|---:|
| Software Development & Programming | 21 |
| Game Development | 5 |
| 3D Design & Modeling | 5 |
| Graphic & UI Design | 3 |
| Video Editing & Visual Effects | 3 |
| Audio Production & Music | 5 |
| **Total** | **42** |

## How to Use the Updater

The built-in updater allows you to manually replace your current TORTTRACK executable with a newer version without having to reinstall the application manually.

### Step 1. Prepare the Update

Open the directory containing your current `TORTTRACK.Public.exe`.

Create a folder named `new` next to the executable.

Your directory should look like this:

```text
TORTTRACK-Public/
│
├── TORTTRACK.Public.exe
│
└── new/
    └── TORTTRACK.Public.exe
```

### Step 2. Place the New Executable

Download or build the newer version of TORTTRACK.

Copy the new `TORTTRACK.Public.exe` into the `new` folder.

Make sure the replacement executable has the correct filename.

**Important:** Do not replace the original executable manually while TORTTRACK is running.

### Step 3. Start the Update

There are two ways to start the updater:

**Method 1: Keyboard Shortcut**

1. Open the running TORTTRACK console.
2. Press `U`.
3. The updater will begin the replacement process.

**Method 2: Command Line**

Open a terminal in the application directory and execute:

```powershell
TORTTRACK.Public.exe update
```

### Step 4. Automatic Replacement

Once started, the updater:

1. Locates the replacement executable.
2. Prepares a temporary copy.
3. Closes the currently running TORTTRACK process.
4. Waits for Windows to release the original executable.
5. Replaces the original executable with the new version.
6. Automatically launches the updated application.

### Using a Custom Update Location

You can also specify a different directory containing the replacement executable:

```powershell
TORTTRACK.Public.exe update "C:\Updates"
```

Alternatively, provide the direct path to an executable:

```powershell
TORTTRACK.Public.exe update "C:\Updates\TORTTRACK.Public.exe"
```

When a directory is provided, the updater selects the executable with the latest modification date.

### Important Notes

- The `new` folder must be created manually if it does not already exist.
- The replacement executable must already be available locally.
- The updater does not automatically download releases from GitHub.
- The updater does not compare application versions or verify executable signatures.
- Make sure the replacement executable comes from a trusted source.
- Keep a backup of your current executable if you want to be able to restore it manually.

---

# License

TORTTRACK-Public is open-source software licensed under the **MIT License**.

You are free to use, modify, distribute, and incorporate the project according to the terms of the MIT License.

See the `LICENSE` file for the complete license text.

---

# Credits

**Created by tortsous.**

TORTTRACK-Public is developed as an independent project focused on application activity recognition and Discord Rich Presence integration.

---

<div align="center">

# TORTTRACK-Public

### DevStats

**Your workflow. Your projects. Your Discord presence.**

*Your track is in safe hands.*

Made with C# and Discord Rich Presence.

**Created by tortsous.**

</div>
