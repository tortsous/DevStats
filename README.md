# DevStats — TORTTRACK-Public

**TORTTRACK-Public** is a lightweight, standalone C# console utility for Windows that automatically detects your active development, game design, 3D modeling, graphics, video, or audio software and broadcasts your real-time workflow to **Discord Rich Presence**.

> *Your track is in safe hands.*

---

## Features

- **Real-Time Window & Process Tracking:** Monitors the active foreground window every second via Windows API (`user32.dll`).
- **Deep Visual Studio Integration:** Connects directly to Visual Studio (`VisualStudio.DTE.18.0` via COM/OLE) to fetch the exact active **Solution** or **Project** name, rather than just relying on the window title.
- **Smart Workspace & File Detection:** Parses window titles, strips application prefixes/suffixes, and extracts clean project or file names for 40+ creative and development tools.
- **Zero-Friction Built-in Updater:** Includes an integrated self-updater (`TerminalUpdater`) triggered via a single keypress (`U`) or CLI argument (`update`).
- **Fully Self-Contained:** Compiles into a single portable `.exe` with no external `.NET` runtime installation required on the target machine.

---

## How Project & Statistics Detection Works

TORTTRACK displays the following telemetry both in the console UI and in your Discord profile:

| Field | Discord Rich Presence Mapping | How It Is Detected |
| :--- | :--- | :--- |
| **Application** | `Developing in {App Name}` | Matched by active foreground process name (e.g., `devenv`, `Code`, `blender`). |
| **Project / File** | `Working on: {Project Name}` | Extracted via COM API (for Visual Studio) or parsed from the active window title. |
| **Elapsed Time** | `00:00:00 elapsed` | Session timer initialized when TORTTRACK connects to Discord. |
| **App Icon** | `LargeImageKey` | Mapped to the corresponding `imageKey` uploaded in your Discord Developer Portal. |
| **Category** | Console UI (`[TYPE]`) | Categorized into *Development*, *Game Development*, *3D Design*, *Design*, *Video Editing*, or *Audio Production*. |

### Project Detection Behavior by App Type

Depending on how each program formats its window title or exposes its API, project detection works in one of three ways:

1. **Direct API Detection (Exact Project/Solution Name):**
   - **Visual Studio (`devenv`)**: Uses `EnvDTE` (`VisualStudio.DTE.18.0`) to retrieve the exact active project name inside your solution (`ActiveSolutionProjects`), falling back to the `.sln` filename if no specific project is selected.
2. **Title-Parsed Project / File Detection (Shows Active File or Workspace):**
   - **IDEs & Editors** (*VS Code, Rider, IntelliJ, PyCharm, WebStorm, Cursor, Windsurf, Zed, Sublime Text, Notepad++, etc.*): Extracts the active file or workspace name from the window title (e.g., `Program.cs - Visual Studio Code` → `Program`).
   - **Game Engines** (*Unity, Unreal Engine, Godot, Roblox Studio*): Extracts the open project or scene name from the title prefix/suffix.
   - **3D, Graphics, Video & Audio** (*Blender, Photoshop, Illustrator, Figma, Premiere Pro, After Effects, DaVinci Resolve, FL Studio, REAPER, Audacity*): Extracts the active document, composition, or track name from the window title.
3. **Fallback / Process-Only Detection (Shows Application Name):**
   - Apps that do not expose the active file in their main window title (or when on a start screen/empty workspace) fall back to displaying the application's name (e.g., `Working on: Ableton Live` or `Working on: GameMaker`).

---

## Supported Applications (42 Total)

To display icons properly in Discord, upload square images (`512x512` or `1024x1024` PNG) to **Rich Presence → Art Assets** in your Discord Developer Portal using the exact **Asset Key** listed below.

### 1. Development & IDEs (21)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| Visual Studio | `devenv` | `visualstudio` | Exact Project / Solution (via DTE API) |
| Visual Studio Code | `Code` | `vscode` | Window Title (File / Workspace) |
| VS Code Insiders | `Code - Insiders` | `vscode` | Window Title (File / Workspace) |
| JetBrains Rider | `rider64` | `rider` | Window Title (Project / File) |
| IntelliJ IDEA | `idea64` | `intellij` | Window Title (Project / File) |
| PyCharm | `pycharm64` | `pycharm` | Window Title (Project / File) |
| WebStorm | `webstorm64` | `webstorm` | Window Title (Project / File) |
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
| Cursor | `Cursor` | `cursor` | Window Title (File / Workspace) |
| Windsurf | `Windsurf` | `windsurf` | Window Title (File / Workspace) |
| VSCodium | `VSCodium` | `vscodium` | Window Title |

### 2. Game Development (5)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| Roblox Studio | `RobloxStudioBeta` | `roblox` | Window Title (Place Name) |
| Unity | `Unity` | `unity` | Window Title (Project / Scene) |
| Unreal Engine | `UnrealEditor` | `unreal` | Window Title (Project Name) |
| Godot | `Godot` | `godot` | Window Title (Project / Scene) |
| GameMaker | `GameMaker` | `gamemaker` | Window Title / App Name |

### 3. 3D Design & Modeling (5)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| Blender | `blender` | `blender` | Window Title (`.blend` file) |
| Autodesk Maya | `maya` | `maya` | Window Title |
| 3ds Max | `3dsmax` | `3dsmax` | Window Title |
| Cinema 4D | `Cinema 4D` | `cinema4d` | Window Title |
| ZBrush | `ZBrush` | `zbrush` | Window Title |

### 4. Graphic & UI Design (3)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| Photoshop | `Photoshop` | `photoshop` | Window Title (Document Name) |
| Illustrator | `Illustrator` | `illustrator` | Window Title (Document Name) |
| Figma | `Figma` | `figma` | Window Title (Design File) |

### 5. Video Editing & VFX (3)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| Premiere Pro | `Adobe Premiere Pro` | `premiere` | Window Title (Project Name) |
| After Effects | `AfterFX` | `aftereffects` | Window Title (`.aep` Project) |
| DaVinci Resolve | `Resolve` | `davinci` | Window Title (Project Name) |

### 6. Audio Production (5)

| Application | Process Name | Discord Asset Key (`imageKey`) | Project/File Detection |
| :--- | :--- | :--- | :--- |
| FL Studio | `FL64` | `flstudio` | Window Title (`.flp` Project) |
| Ableton Live | `Ableton Live` | `ableton` | Window Title / App Name |
| REAPER | `reaper` | `reaper` | Window Title (Project Name) |
| Cubase | `Cubase` | `cubase` | Window Title |
| Audacity | `audacity` | `audacity` | Window Title (Project Name) |

---

## Quick Start (For Regular Users)

If you just want to run the ready-to-use `.exe` without editing any code:

1. Download the pre-built release archive (`.zip`) from the **Releases** page and extract it anywhere on your PC.
2. Make sure the **Discord Desktop** client is open and running.
3. Double-click **`TORTTRACK.Public.exe`** to start tracking automatically.

---

## How to Edit Source Code & Build Your Own `.exe`

If you want to customize `Program.cs` (use your own Discord Application ID, change button links, or add new apps) and compile an updated `.exe`:

### Prerequisites
- Windows 10 / 11 (x64)
- [.NET 10.0 SDK](https://microsoft.com "Download .NET 10.0 SDK") installed on your PC
- Discord Desktop Client running

### Step-by-Step Guide

1. **Extract Source Files:**
   - Download the repository and extract **`original master codes.zip`** directly into the root folder (`DevStats-main`) so the `DevStats` folder is placed alongside `Devstats.slnx`:
     ```text
     DevStats-main/
     ├── Devstats.slnx
     ├── README.md
     └── DevStats/
         ├── Program.cs
         └── TORTTRACK.Public.csproj
     ```

2. **Create a Discord Application (Optional if using your own ID):**
   - Go to the [Discord Developer Portal](https://discord.com "Discord Developer Portal") and click **New Application**.
   - Copy your **Application ID** from the *General Information* tab.
   - *(Optional)* Go to **Rich Presence → Art Assets** and upload icons matching the `imageKey` names from the tables above.

3. **Edit `Program.cs`:**
   - Open `DevStats\Program.cs` in any editor (Visual Studio, VS Code, Notepad++, or Notepad).
   - Paste your Application ID (or make any other code edits) and save the file (`Ctrl + S`):
     ```csharp
     private const string ApplicationId = "YOUR DDP APPLICATION ID";
     ```
   - *(Optional)* Customize the profile button label and URL inside `Program.cs`:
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

4. **Open PowerShell in the Root Folder (`DevStats-main`):**
   - Open the `DevStats-main` folder in File Explorer (where the `DevStats` subfolder is visible).
   - Click the address bar at the top, type **`powershell`**, and press **`Enter`**.

5. **Compile Your Updated `.exe`:**
   - Run the following command to build a standalone single-file executable inside a new **`TORTTRACK.Public updated`** folder:
     ```powershell
Будьте обачні, використовуючи код.
dotnet publish ".\DevStats\TORTTRACK.Public.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:AssemblyName=TORTTRACK.Public -o ".\TORTTRACK.Public updated"
```
6. Run Your Updated Build:
	• Open the newly created .\TORTTRACK.Public updated folder and launch TORTTRACK.Public.exe.
	• Whenever you edit DevStats\Program.cs again in the future, simply save the file and re-run the same PowerShell command from DevStats-main to refresh your build.

Controls & Built-in Updater

While TORTTRACK.Public.exe is running in the console:
• Press ESC — Gracefully clears your Discord Rich Presence and exits the program.
• Press U — Triggers the built-in TerminalUpdater (if a newer binary is placed inside a \new subfolder next to the running .exe).

License

This project is open-source and licensed under the MIT License — see the LICENSE file for details.
Original author: tortsous.
