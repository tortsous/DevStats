<div align="center">

# TORTTRACK-Public

### DevStats

**Real-time development activity tracking for Discord Rich Presence.**

*Your track is in safe hands.*

<br>

![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-68217A?style=for-the-badge&logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Discord](https://img.shields.io/badge/Discord-Rich%20Presence-5865F2?style=for-the-badge&logo=discord&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

</div>

---

## Overview

**TORTTRACK-Public** is a lightweight, standalone C# console utility for Windows that automatically detects your active development, game development, 3D modeling, graphic design, video editing, and audio production software.

It broadcasts your current workflow directly to your **Discord profile through Rich Presence**, displaying the application you're using, your active project or file, and your session duration.

Whether you're writing code, building a game, creating 3D models, editing videos, or producing music, TORTTRACK keeps your Discord status synchronized with your activity.

---

## Features

- **Real-Time Application Tracking**  
  Monitors your active foreground window every second using the Windows API (`user32.dll`).

- **Deep Visual Studio Integration**  
  Connects directly to Visual Studio through COM/OLE (`VisualStudio.DTE.18.0`) to retrieve the exact active solution or project name.

- **Smart Project & File Detection**  
  Analyzes window titles, removes application prefixes and suffixes, and extracts clean project or file names across 40+ supported applications.

- **Automatic Application Recognition**  
  Identifies the active application through its process name and automatically assigns the appropriate category and Discord image asset.

- **Built-in Terminal Updater**  
  Update your executable with a single keypress (`U`) or launch the updater using the `update` command-line argument.

- **Standalone Executable**  
  Compiles into a single portable `.exe` file with no external .NET Runtime installation required on the target machine.

---

## How It Works

TORTTRACK collects information about your active application and sends it to Discord Rich Presence.

| Information | Discord Rich Presence | Detection Method |
|:---|:---|:---|
| Application | `Developing in {App Name}` | Active foreground process |
| Project / File | `Working on: {Project Name}` | COM API or window title parsing |
| Session Duration | `00:00:00 elapsed` | Timer initialized on Discord connection |
| Application Icon | `LargeImageKey` | Discord Art Asset (`imageKey`) |
| Application Category | `[TYPE]` | Automatic application categorization |

### Project Detection Methods

TORTTRACK uses three different methods depending on the application.

**1. Direct API Detection**

Visual Studio (`devenv`) uses the `EnvDTE` COM API to retrieve the exact active project name through `ActiveSolutionProjects`.

If no specific project is selected, TORTTRACK falls back to the solution (`.sln`) filename.

**2. Window Title Parsing**

For most applications, TORTTRACK analyzes the active window title to extract the project, workspace, document, or file name.

Examples:

- `Program.cs - Visual Studio Code` → `Program`
- `MyGame - Unity` → `MyGame`
- `MyProject.blend - Blender` → `MyProject.blend`

**3. Process-Based Fallback**

If an application does not expose an active project or document in its window title, TORTTRACK displays the application name instead.

For example:

`Working on: Ableton Live`

---

## Supported Applications

**42 supported applications across 6 categories.**

To display application icons correctly in Discord, upload square PNG images (512×512 or 1024×1024) to:

**Discord Developer Portal → Your Application → Rich Presence → Art Assets**

Use the exact asset keys listed below.

<details>
<summary><b>1. Development & IDEs (21)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| Visual Studio | `devenv` | `visualstudio` | Direct API |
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

</details>

<details>
<summary><b>2. Game Development (5)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| Roblox Studio | `RobloxStudioBeta` | `roblox` | Window Title |
| Unity | `Unity` | `unity` | Window Title |
| Unreal Engine | `UnrealEditor` | `unreal` | Window Title |
| Godot | `Godot` | `godot` | Window Title |
| GameMaker | `GameMaker` | `gamemaker` | Window Title / Process |

</details>

<details>
<summary><b>3. 3D Design & Modeling (5)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| Blender | `blender` | `blender` | Window Title |
| Autodesk Maya | `maya` | `maya` | Window Title |
| 3ds Max | `3dsmax` | `3dsmax` | Window Title |
| Cinema 4D | `Cinema 4D` | `cinema4d` | Window Title |
| ZBrush | `ZBrush` | `zbrush` | Window Title |

</details>

<details>
<summary><b>4. Graphic & UI Design (3)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| Photoshop | `Photoshop` | `photoshop` | Window Title |
| Illustrator | `Illustrator` | `illustrator` | Window Title |
| Figma | `Figma` | `figma` | Window Title |

</details>

<details>
<summary><b>5. Video Editing & VFX (3)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| Premiere Pro | `Adobe Premiere Pro` | `premiere` | Window Title |
| After Effects | `AfterFX` | `aftereffects` | Window Title |
| DaVinci Resolve | `Resolve` | `davinci` | Window Title |

</details>

<details>
<summary><b>6. Audio Production (5)</b></summary>

| Application | Process Name | Asset Key | Detection |
|:---|:---|:---|:---|
| FL Studio | `FL64` | `flstudio` | Window Title |
| Ableton Live | `Ableton Live` | `ableton` | Window Title / Process |
| REAPER | `reaper` | `reaper` | Window Title |
| Cubase | `Cubase` | `cubase` | Window Title |
| Audacity | `audacity` | `audacity` | Window Title |

</details>

---

## Quick Start

### For Regular Users

You don't need Visual Studio or any programming knowledge to use TORTTRACK.

1. Download the latest release archive (`.zip`) from the **Releases** page.
2. Extract the archive anywhere on your computer.
3. Make sure the Discord Desktop Client is running.
4. Launch `TORTTRACK.Public.exe`.

That's it. TORTTRACK will automatically detect your active applications and synchronize your Discord Rich Presence.

---

## Building From Source

Want to customize your Discord Application ID, change profile buttons, add supported applications, or modify the program itself?

Follow the instructions below.

### Requirements

- Windows 10 / 11 (x64).
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).
- Discord Desktop Client.

### 1. Extract the Source Files

Download the repository and extract `original master codes.zip` directly into the `DevStats-main` root directory.

Your folder structure should look like this:

```text
DevStats-main/
├── Devstats.slnx
├── README.md
└── DevStats/
    ├── Program.cs
    └── TORTTRACK.Public.csproj
```

### 2. Create a Discord Application

If you want to use your own Discord Application ID:

1. Open the [Discord Developer Portal](https://discord.com/developers/applications).
2. Click **New Application**.
3. Copy your **Application ID** from the General Information section.
4. Optionally, navigate to **Rich Presence → Art Assets** and upload your application icons.

Make sure your uploaded asset names match the `imageKey` values used in `Program.cs`.

### 3. Edit Program.cs

Open:

`DevStats/Program.cs`

You can use Visual Studio, VS Code, Notepad++, or any other text editor.

Find the following line and replace the value with your Discord Application ID:

```csharp
private const string ApplicationId = "YOUR DDP APPLICATION ID";
```

You can also customize the Discord profile button:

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

Save your changes using `Ctrl + S`.

### 4. Open PowerShell

1. Open the `DevStats-main` folder in Windows File Explorer.
2. Click the address bar.
3. Type `powershell`.
4. Press `Enter`.

PowerShell will open directly in your project directory.

### 5. Build the Executable

Run the following command:

```powershell
dotnet publish ".\DevStats\TORTTRACK.Public.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:AssemblyName=TORTTRACK.Public -o ".\TORTTRACK.Public updated"
```

After the build completes, a new directory will be created:

```text
TORTTRACK.Public updated/
└── TORTTRACK.Public.exe
```

Your updated standalone executable is now ready.

### 6. Run Your Updated Build

Open the `TORTTRACK.Public updated` folder and launch:

`TORTTRACK.Public.exe`

Whenever you modify `DevStats/Program.cs`, simply save your changes and execute the same PowerShell command again.

Your executable will be rebuilt with the latest source code.

---

## Controls & Built-in Updater

TORTTRACK includes a built-in terminal updater.

| Key / Command | Action |
|:---|:---|
| `ESC` | Gracefully clears Discord Rich Presence and exits the application. |
| `U` | Launches the built-in `TerminalUpdater`. |
| `update` | Starts the updater through a command-line argument. |

### Updating Through TerminalUpdater

When using the `U` key, the updater checks for a newer executable inside a `new` subdirectory located next to the currently running executable.

Expected directory structure:

```text
TORTTRACK-Public/
├── TORTTRACK.Public.exe
└── new/
    └── TORTTRACK.Public.exe
```

---

## License

This project is open-source software licensed under the **MIT License**.

See the `LICENSE` file for more information.

---

<div align="center">

**TORTTRACK-Public**

*Your track is in safe hands.*

Developed by **tortsous**.

</div>
