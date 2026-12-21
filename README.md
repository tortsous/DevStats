# DevStats - fully functional
# TORTTRACK-Public

Discord Rich Presence tracker for IDEs, game engines, 3D, design, video, and audio software.

## How to Build & Run

1. Open [Discord Developer Portal](https://discord.com) and create a new application.
2. Copy your **Application ID** and paste it into `Program.cs`:
   ```csharp
   private const string ApplicationId = "YOUR DDP APPLICATION ID";
   ```
3. Build a standalone single-file `.exe` using the terminal:
   ```powershell
   dotnet publish ".\Devstats\TORTTRACK-Public.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ".\TORTTRACK-Public"
   ```
4. Run `TORTTRACK.exe` from the output folder.

## Updating

To update an existing build:
1. Build the new `.exe` into a `new` subfolder (`-o ".\TORTTRACK-Public\new"`).
2. Press **`U`** inside the running application window (or run `TORTTRACK.exe update` in terminal).

