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

**TORTTRACK-Public** is a lightweight, standalone C# application for Windows that automatically detects your active development, game development, 3D modeling, graphic design, video editing, and audio production software.

It synchronizes your current workflow with your Discord profile through **Discord Rich Presence**, displaying:

- The application you are currently using.
- The detected project, workspace, or active file.
- Your current session duration.
- The corresponding application icon.
- Your application category.

TORTTRACK is designed for developers, programmers, game creators, designers, 3D artists, video editors, and music producers.

Whether you're writing code, developing a game, creating 3D models, editing videos, or producing music, TORTTRACK keeps your Discord activity synchronized with your work.

---

# Features

| Feature | Description |
|:---|:---|
| Real-Time Tracking | Monitors the active foreground window every second. |
| Process Recognition | Identifies applications through their Windows process names. |
| Project Detection | Extracts project, workspace, and file names from window titles. |
| Visual Studio Integration | Uses COM/OLE and EnvDTE for direct project and solution detection. |
| Automatic Categorization | Classifies applications into six professional categories. |
| Discord Rich Presence | Displays your current activity directly on your Discord profile. |
| Application Art Assets | Supports individual Discord icons through LargeImageKey. |
| Session Timer | Tracks elapsed time since the Discord connection starts. |
| Built-in Updater | Includes TerminalUpdater with keyboard and command-line activation. |
| Portable Executable | Supports standalone single-file publishing without an external .NET Runtime. |

---

# Supported Applications

TORTTRACK currently includes **42 predefined application entries across 6 categories**.

Each application has an associated process name, Discord asset key, and detection method.

## 1. Development & Programming

**21 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| Visual Studio | `devenv` | `visualstudio` | Direct COM API |
| Visual Studio Code | `Code` | `vscode` | Window Title |
| VS Code Insiders | `Code - Insiders` | `vscode` | Window Title |
| JetBrains Rider | `rider64` | `rider` | Window Title |
| IntelliJ IDEA | `idea64` | `intellij` | Window Title |
| PyCharm | `pycharm64` | `pycharm` | Window Title |
| WebStorm | `webstorm64` | `webstorm` | Window Title |
| PhpStorm | `phpstorm64` | `phpstorm` | Window Title |
| CLion | `clion64` | `clion` | Window Title |
| GoLand | `goland64` | `goland` | Window Title |
| RubyMine | `rubymine64` | `rubymine` | Window Title |
| DataGrip | `datagrip64` | `datagrip` | Window Title |
| Android Studio | `studio64` | `androidstudio` | Window Title |
| Eclipse | `eclipse` | `eclipse` | Window Title |
| NetBeans | `netbeans` | `netbeans` | Window Title |
| Zed | `zed` | `zed` | Window Title |
| Sublime Text | `sublime_text` | `sublime` | Window Title |
| Notepad++ | `notepad++` | `notepad` | Window Title |
| Cursor | `Cursor` | `cursor` | Window Title |
| Windsurf | `Windsurf` | `windsurf` | Window Title |
| VSCodium | `VSCodium` | `vscodium` | Window Title |

### Supported Development Projects

TORTTRACK can identify project or file names associated with development work in these environments.

Examples of development technologies and project types include:

- C#
- .NET
- C
- C++
- Java
- Kotlin
- Python
- JavaScript
- TypeScript
- PHP
- Ruby
- Go
- Rust
- HTML
- CSS
- SQL
- Web Development
- Desktop Applications
- Mobile Applications
- Backend Development
- Frontend Development

**Important:** TORTTRACK does not inspect source code to determine the programming language. These technologies are examples of projects that can be worked on in supported editors and IDEs.

### Visual Studio Integration

Visual Studio has dedicated project detection through the `EnvDTE` COM API.

TORTTRACK attempts to retrieve:

1. The active Visual Studio project.
2. The currently opened solution.
3. The solution filename as a fallback.

This provides more accurate project identification than relying exclusively on window titles.

The configured Visual Studio COM identifier is:

`VisualStudio.DTE.18.0`

---

## 2. Game Development

**5 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| Roblox Studio | `RobloxStudioBeta` | `roblox` | Window Title |
| Unity | `Unity` | `unity` | Window Title |
| Unreal Engine | `UnrealEditor` | `unreal` | Window Title |
| Godot | `Godot` | `godot` | Window Title |
| GameMaker | `GameMaker` | `gamemaker` | Window Title / Process |

### Supported Game Development Projects

**Roblox Studio**
- Roblox Experiences.
- Multiplayer Games.
- Game Maps.
- Luau Scripts.
- Weapon Systems.
- Game UI.
- Character Systems.
- Gameplay Mechanics.

**Unity**
- 2D Games.
- 3D Games.
- Mobile Games.
- VR / AR Projects.
- Simulators.
- Game Prototypes.

**Unreal Engine**
- Unreal Engine Projects.
- C++ Game Development.
- Blueprint Projects.
- 3D Games.
- Architectural Visualization.

**Godot**
- 2D Projects.
- 3D Projects.
- GDScript Projects.
- C# Projects.

**GameMaker**
- 2D Games.
- GML Projects.
- Game Prototypes.

TORTTRACK identifies the game development application and extracts available project or scene information from its window title.

It does not directly inspect game engine internals or game source files.

---

## 3. 3D Design & Modeling

**5 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| Blender | `blender` | `blender` | Window Title |
| Autodesk Maya | `maya` | `maya` | Window Title |
| 3ds Max | `3dsmax` | `3dsmax` | Window Title |
| Cinema 4D | `Cinema 4D` | `cinema4d` | Window Title |
| ZBrush | `ZBrush` | `zbrush` | Window Title |

### Supported 3D Workflows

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

Example:

```text
Character.blend - Blender
```

Discord activity:

```text
Developing in Blender
Working on: Character.blend
```

The actual project name depends on the information exposed by the application's window title.

---

## 4. Graphic & UI Design

**3 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| Adobe Photoshop | `Photoshop` | `photoshop` | Window Title |
| Adobe Illustrator | `Illustrator` | `illustrator` | Window Title |
| Figma | `Figma` | `figma` | Window Title |

### Supported Design Workflows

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

Discord activity:

```text
Working on: MainMenu
```

---

## 5. Video Editing & Visual Effects

**3 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| Adobe Premiere Pro | `Adobe Premiere Pro` | `premiere` | Window Title |
| Adobe After Effects | `AfterFX` | `aftereffects` | Window Title |
| DaVinci Resolve | `Resolve` | `davinci` | Window Title |

### Supported Video Workflows

- Video Editing.
- Motion Graphics.
- Visual Effects.
- Compositing.
- Color Grading.
- Video Production.
- Cinematic Editing.
- Intro Creation.
- Text Animation.
- YouTube Content Creation.
- Advertising Videos.
- Promotional Videos.

Example:

```text
Trailer.aep - After Effects
```

Discord activity:

```text
Developing in After Effects
Working on: Trailer
```

---

## 6. Audio Production & Music

**5 applications**

| Application | Process Name | Discord Asset Key | Detection |
|:---|:---|:---|:---|
| FL Studio | `FL64` | `flstudio` | Window Title |
| Ableton Live | `Ableton Live` | `ableton` | Window Title / Process |
| REAPER | `reaper` | `reaper` | Window Title |
| Cubase | `Cubase` | `cubase` | Window Title |
| Audacity | `audacity` | `audacity` | Window Title |

### Supported Audio Workflows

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

Discord activity:

```text
Developing in FL Studio
Working on: MyTrack
```

---

# Project Detection System

TORTTRACK uses three detection methods.

## 1. Direct API Detection

Used specifically for Visual Studio.

The application communicates with Visual Studio through COM/OLE and `EnvDTE`.

It attempts to retrieve the actual project and solution names rather than relying entirely on the window title.

## 2. Window Title Parsing

Used by most supported applications.

TORTTRACK reads the active window title and extracts available project or file information.

Examples:

| Window Title | Extracted Name |
|:---|:---|
| `Program.cs - Visual Studio Code` | `Program` |
| `MyGame - Unity` | `MyGame` |
| `Character.blend - Blender` | `Character.blend` |
| `MainMenu.psd - Photoshop` | `MainMenu` |
| `Trailer.aep - After Effects` | `Trailer` |

The extraction result depends on the title format used by each application.

## 3. Process-Based Fallback

If the application does not expose a project or file name through its window title, TORTTRACK can fall back to the application name.

Example:

```text
Developing in Blender
Working on: Blender
```

This allows the application to remain recognizable even when no project information is available.

---

# What TORTTRACK Supports

The following table describes the capabilities of the current detection architecture.

| Capability | Support |
|:---|:---:|
| Active application detection | Yes |
| Windows process recognition | Yes |
| Foreground window monitoring | Yes |
| Window title retrieval | Yes |
| Project name extraction | Yes, when available |
| File name extraction | Yes, when available |
| Visual Studio COM integration | Yes |
| Application categorization | Yes |
| Discord Rich Presence | Yes |
| Custom Discord application icons | Yes |
| Session timer | Yes |
| Application-specific asset keys | Yes |
| Standalone executable publishing | Yes |
| Built-in executable updater | Yes |
| Automatic programming language detection | No |
| Source code analysis | No |
| Git branch detection | No |
| Git commit tracking | No |
| Line-of-code statistics | No |
| Open editor tab tracking | No |
| Dependency analysis | No |
| Automatic task recognition | No |
| Simultaneous tracking of all open applications | No |

---

# Unsupported Applications

TORTTRACK currently uses a predefined application recognition system.

Applications not included in its supported process list are not guaranteed to be recognized as individual applications.

The following programs are not included in the current list of 42 predefined applications.

## Development & IDEs

| Application | Status |
|:---|:---:|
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
|:---|:---:|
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
|:---|:---:|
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
|:---|:---:|
| Krita | Not included |
| GIMP | Not included |
| Affinity Photo | Not included |
| Affinity Designer | Not included |
| CorelDRAW | Not included |
| Paint.NET | Not included |
| Inkscape | Not included |
| Canva | Not included |

## Video Editing & VFX

| Application | Status |
|:---|:---:|
| CapCut | Not included |
| VEGAS Pro | Not included |
| Final Cut Pro | Not included |
| Shotcut | Not included |
| Kdenlive | Not included |
| Filmora | Not included |
| OBS Studio | Not included |

## Audio Production

| Application | Status |
|:---|:---:|
| Studio One | Not included |
| Pro Tools | Not included |
| Logic Pro | Not included |
| Bitwig Studio | Not included |
| LMMS | Not included |
| Sound Forge | Not included |
| Adobe Audition | Not included |

**Note:** Not included does not necessarily mean technically incompatible. Additional applications can potentially be integrated by adding their process recognition, detection rules, and Discord asset mappings.

---

# Important Limitations

TORTTRACK is an application activity tracker, not a source code analyzer or a complete development analytics platform.

### Windows Only

The current implementation relies on Windows APIs, including `user32.dll`.

Linux and macOS are not supported by the current implementation.

### Foreground Application Only

TORTTRACK tracks the application currently occupying the foreground.

It does not automatically report every application running in the background.

### Project Detection Depends on Application Behavior

Most applications are detected through their window titles.

If an application does not include project information in its title, TORTTRACK may display only the application name.

### No Source Code Inspection

TORTTRACK does not read, upload, or analyze your source code to determine what you are developing.

Project identification is based on application metadata and window information.

### Browser-Based Applications

Browser-based development environments are not independently recognized through their web application names by the current predefined process list.

For example, using an online IDE inside Chrome may result in Chrome being detected instead.

---

# Discord Rich Presence

TORTTRACK communicates with Discord and updates your activity automatically.

### Displayed Information

| Discord Field | Description |
|:---|:---|
| Details | Current application name |
| State | Active project or file |
| Start Timestamp | Session start time |
| Large Image | Application-specific icon |
| Buttons | Configured profile links |

### Application Icons

Each supported application has its own `LargeImageKey`.

To display the correct icons, upload the corresponding images to:

**Discord Developer Portal → Your Application → Rich Presence → Art Assets**

Recommended image sizes:

- 512 × 512 PNG.
- 1024 × 1024 PNG.

Asset names must match the keys configured in the application.

---

# Quick Start

## For Regular Users

No programming knowledge or development environment is required.

1. Download the latest release archive from GitHub Releases.
2. Extract the `.zip` archive.
3. Start the Discord Desktop Client.
4. Run `TORTTRACK.Public.exe`.

TORTTRACK will automatically begin monitoring your active application.

---

# Building From Source

## Requirements

- Windows 10 / 11 (x64).
- .NET 10.0 SDK.
- Discord Desktop Client.
- Source repository files.

## Project Structure

```text
DevStats-main/
├── Devstats.slnx
├── README.md
└── DevStats/
    ├── Program.cs
    └── TORTTRACK.Public.csproj
```

## Configure Discord Application ID

Open:

`DevStats/Program.cs`

Find:

```csharp
private const string ApplicationId = "YOUR DDP APPLICATION ID";
```

Replace the value with your Discord Application ID.

You can obtain it from the Discord Developer Portal.

## Customize Discord Buttons

You can also change the button displayed on your Discord profile.

```csharp
Buttons = new DiscordRPC.Button[]
{
    new DiscordRPC.Button
    {
        Label = "MY ACHIEVEMENTS",
        Url = "https://github.com"
    }
}
```

## Publish a Standalone Executable

Open PowerShell in the repository root and execute:

```powershell
dotnet publish ".\DevStats\TORTTRACK.Public.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:AssemblyName=TORTTRACK.Public -o ".\TORTTRACK.Public updated"
```

The resulting executable will be located in:

```text
TORTTRACK.Public updated/
└── TORTTRACK.Public.exe
```

The executable includes the .NET runtime and does not require a separate runtime installation on the target Windows x64 machine.

---

# Controls & Built-in Updater

| Key / Argument | Action |
|:---|:---|
| `ESC` | Clears Discord Rich Presence and exits TORTTRACK. |
| `U` | Starts the built-in TerminalUpdater. |
| `update` | Starts the updater through a command-line argument. |

### Updater Directory Structure

When using the `U` key, the updater expects a newer executable inside the `new` directory next to the running executable.

```text
TORTTRACK-Public/
├── TORTTRACK.Public.exe
└── new/
    └── TORTTRACK.Public.exe
```

---

# Compatibility Summary

| Category | Applications |
|:---|---:|
| Development & IDEs | 21 |
| Game Development | 5 |
| 3D Design & Modeling | 5 |
| Graphic & UI Design | 3 |
| Video Editing & VFX | 3 |
| Audio Production | 5 |
| **Total** | **42** |

---

# License

This project is open-source software licensed under the **MIT License**.

See the `LICENSE` file for more information.

## Discord Developer Portal (DDP) Customization

TORTTRACK uses your Discord Application configuration from the **Discord Developer Portal (DDP)**.

By creating your own Discord Application and entering its Application ID in the corresponding field in `Program.cs`, you can customize its identity and appearance on Discord.

The following elements are managed through the DDP:

- **Application Name:** The name displayed for your Discord Application.
- **Application Avatar:** The main icon of your Discord Application.
- **Rich Presence Art Assets:** Custom images used to represent detected applications.
- **Application Description:** Information associated with your Discord Application.
- **Other Application Settings:** Additional configuration options provided by the Discord Developer Portal.

**Default Application Name:** `TORTTRACK`

If you decide to keep the default name, no changes are necessary.

**Important:** TORTTRACK uses the Discord Application associated with your configured Application ID. Its identity, appearance, and available Rich Presence assets are managed through the Discord Developer Portal.

This allows you to personalize your Discord activity without changing the core TORTTRACK source code.
---

<div align="center">

# TORTTRACK-Public

**Your workflow. Your projects. Your Discord presence.**

*Your track is in safe hands.*

Created by **tortsous**.

</div>
