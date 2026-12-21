/*
    tortsous discord DRP
    your status is in safe hands.

                     .-=================-.
             .-''                     ''-.
          .-'                             '-.
        .'                                   '.
       /                                       \
      /                                         \

     |                                           |
     |                                           |
     |       /\       /\       /\       /\       |
     |      /  \     /  \     /  \     /  \      |
     |     /____\   /____\   /____\   /____\     |
     |    /______\ /______\ /______\ /______\    |
     |                                           |
      \                                         /
       '.                                     .'
         '-.                               .-'
            ''-=======================-''
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DiscordRPC;
using EnvDTE;

public class SupportedApplication
{
    public string Name { get; set; }
    public string ProcessName { get; set; }
    public string Category { get; set; }
    public string ImageKey { get; set; }

    public SupportedApplication(
        string name,
        string processName,
        string category,
        string imageKey)
    {
        Name = name;
        ProcessName = processName;
        Category = category;
        ImageKey = imageKey;
    }
}

public static class ApplicationRegistry
{
    public static readonly List<SupportedApplication> Applications = new()
    {
        new("Visual Studio", "devenv", "Development", "visualstudio"),
        new("Visual Studio Code", "Code", "Development", "vscode"),
        new("VS Code Insiders", "Code - Insiders", "Development", "vscode"),
        new("JetBrains Rider", "rider64", "Development", "rider"),
        new("IntelliJ IDEA", "idea64", "Development", "intellij"),
        new("PyCharm", "pycharm64", "Development", "pycharm"),
        new("WebStorm", "webstorm64", "Development", "webstorm"),
        new("PhpStorm", "phpstorm64", "Development", "phpstorm"),
        new("CLion", "clion64", "Development", "clion"),
        new("GoLand", "goland64", "Development", "goland"),
        new("RubyMine", "rubymine64", "Development", "rubymine"),
        new("DataGrip", "datagrip64", "Development", "datagrip"),
        new("Android Studio", "studio64", "Development", "androidstudio"),
        new("Eclipse", "eclipse", "Development", "eclipse"),
        new("NetBeans", "netbeans", "Development", "netbeans"),
        new("Zed", "zed", "Development", "zed"),
        new("Sublime Text", "sublime_text", "Development", "sublime"),
        new("Notepad++", "notepad++", "Development", "notepad"),
        new("Cursor", "Cursor", "Development", "cursor"),
        new("Windsurf", "Windsurf", "Development", "windsurf"),
        new("VSCodium", "VSCodium", "Development", "vscodium"),

        new("Roblox Studio", "RobloxStudioBeta", "Game Development", "roblox"),
        new("Unity", "Unity", "Game Development", "unity"),
        new("Unreal Engine", "UnrealEditor", "Game Development", "unreal"),
        new("Godot", "Godot", "Game Development", "godot"),
        new("GameMaker", "GameMaker", "Game Development", "gamemaker"),

        new("Blender", "blender", "3D Design", "blender"),
        new("Autodesk Maya", "maya", "3D Design", "maya"),
        new("3ds Max", "3dsmax", "3D Design", "3dsmax"),
        new("Cinema 4D", "Cinema 4D", "3D Design", "cinema4d"),
        new("ZBrush", "ZBrush", "3D Design", "zbrush"),

        new("Photoshop", "Photoshop", "Design", "photoshop"),
        new("Illustrator", "Illustrator", "Design", "illustrator"),
        new("Figma", "Figma", "Design", "figma"),

        new("Premiere Pro", "Adobe Premiere Pro", "Video Editing", "premiere"),
        new("After Effects", "AfterFX", "Video Editing", "aftereffects"),
        new("DaVinci Resolve", "Resolve", "Video Editing", "davinci"),

        new("FL Studio", "FL64", "Audio Production", "flstudio"),
        new("Ableton Live", "Ableton Live", "Audio Production", "ableton"),
        new("REAPER", "reaper", "Audio Production", "reaper"),
        new("Cubase", "Cubase", "Audio Production", "cubase"),
        new("Audacity", "audacity", "Audio Production", "audacity")
    };

    public static SupportedApplication? DetectActiveApplication()
    {
        IntPtr window = GetForegroundWindow();

        if (window == IntPtr.Zero)
            return null;

        GetWindowThreadProcessId(window, out uint processId);

        if (processId == 0)
            return null;

        try
        {
            System.Diagnostics.Process process =
                System.Diagnostics.Process.GetProcessById((int)processId);

            return Applications.FirstOrDefault(app =>
                string.Equals(
                    app.ProcessName,
                    process.ProcessName,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }
        catch
        {
            return null;
        }
    }

    public static string GetWorkspace()
    {
        IntPtr window = GetForegroundWindow();

        StringBuilder title = new(512);

        GetWindowText(window, title, title.Capacity);

        return title.ToString();
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(
        IntPtr hWnd,
        out uint processId
    );

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(
        IntPtr hWnd,
        StringBuilder text,
        int count
    );
}

static class VisualStudioConnector
{
    public static DTE? GetInstance()
    {
        try
        {
            Type? dteType = Type.GetTypeFromProgID(
                "VisualStudio.DTE.18.0"
            );

            if (dteType == null)
                return null;

            Guid clsid = dteType.GUID;

            GetActiveObject(
                ref clsid,
                IntPtr.Zero,
                out object instance
            );

            return instance as DTE;
        }
        catch
        {
            return null;
        }
    }

    public static string GetProjectName(DTE dte)
    {
        try
        {
            Array projects = (Array)dte.ActiveSolutionProjects;

            if (projects.Length > 0)
            {
                Project project = (Project)projects.GetValue(0)!;

                return project.Name;
            }

            string solutionPath = dte.Solution.FullName;

            if (!string.IsNullOrEmpty(solutionPath))
            {
                return Path.GetFileNameWithoutExtension(solutionPath);
            }

            return "Unknown Project";
        }
        catch
        {
            return "Unknown Project";
        }
    }

    [DllImport("oleaut32.dll")]
    private static extern void GetActiveObject(
        ref Guid clsid,
        IntPtr reserved,
        [MarshalAs(UnmanagedType.IUnknown)]
        out object instance
    );
}

static class ProjectDetector
{
    private static readonly string[] ApplicationSuffixes =
    {
        " - Blender",
        " - Unity",
        " - Unreal Editor",
        " - Unreal Engine",
        " - Roblox Studio",
        " - Visual Studio Code",
        " - Visual Studio",
        " - Cursor",
        " - Windsurf",
        " - Rider",
        " - IntelliJ IDEA",
        " - PyCharm",
        " - WebStorm",
        " - Photoshop",
        " - Illustrator",
        " - Figma",
        " - Premiere Pro",
        " - After Effects",
        " - DaVinci Resolve",
        " - Godot Engine",
        " - Godot",
        " - FL Studio",
        " - REAPER",
        " - Audacity"
    };

    private static readonly string[] ApplicationPrefixes =
    {
        "Blender - ",
        "Unity - ",
        "Unreal Editor - ",
        "Roblox Studio - ",
        "Godot - "
    };

    public static string GetProject(
        SupportedApplication app,
        string workspace)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(workspace))
                return app.Name;

            if (app.ProcessName == "devenv")
            {
                DTE? dte = VisualStudioConnector.GetInstance();

                if (dte != null)
                    return VisualStudioConnector.GetProjectName(dte);
            }

            string project = workspace.Trim();

            foreach (string suffix in ApplicationSuffixes)
            {
                if (project.EndsWith(
                    suffix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    project = project.Substring(
                        0,
                        project.Length - suffix.Length
                    ).Trim();

                    break;
                }
            }

            foreach (string prefix in ApplicationPrefixes)
            {
                if (project.StartsWith(
                    prefix,
                    StringComparison.OrdinalIgnoreCase))
                {
                    project = project.Substring(prefix.Length).Trim();

                    break;
                }
            }

            if (project.Contains("\\") || project.Contains("/"))
                project = Path.GetFileName(project);

            string extension = Path.GetExtension(project);

            if (!string.IsNullOrEmpty(extension))
                project = Path.GetFileNameWithoutExtension(project);

            if (string.IsNullOrWhiteSpace(project))
                return app.Name;

            return project;
        }
        catch
        {
            return app.Name;
        }
    }
}


static class ConsoleUI
{
    public static void Header()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(
        "  ████████╗ ██████╗ ██████╗ ████████╗███████╗ ██████╗ ██╗   ██╗███████╗"
        );
        Console.WriteLine(
        "  ╚══██╔══╝██╔═══██╗██╔══██╗╚══██╔══╝██╔════╝██╔═══██╗██║   ██║██╔════╝"
        );
        Console.WriteLine(
        "     ██║   ██║   ██║██████╔╝   ██║   ███████╗██║   ██║██║   ██║███████╗"
        );
        Console.WriteLine(
        "     ██║   ██║   ██║██╔══██╗   ██║   ╚════██║██║   ██║██║   ██║╚════██║"
        );
        Console.WriteLine(
        "     ██║   ╚██████╔╝██║  ██║   ██║   ███████║╚██████╔╝╚██████╔╝███████║"
        );
        Console.WriteLine(
        "     ╚═╝    ╚═════╝ ╚═╝  ╚═╝   ╚═╝   ╚══════╝ ╚═════╝  ╚══════╝"
        );
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  YOUR TRACK IS IN SAFE HANDS.");
        Console.WriteLine("  -----------------------------------------------");
        Console.WriteLine();
    }
    public static void Log(
    string label,
    string message,
    ConsoleColor color)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  [");
        Console.ForegroundColor = color;
        Console.Write(label);
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("] ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(message);
        Console.ResetColor();
    }
    public static void ApplicationInfo(
    string application,
    string category,
    string workspace,
    string project)
    {
        Console.WriteLine();
        Log("APP", application, ConsoleColor.Cyan);
        Log("TYPE", category, ConsoleColor.Magenta);
        Log("WORKSPACE", workspace, ConsoleColor.White);
        Log("PROJECT", project, ConsoleColor.Green);
        Console.WriteLine();
        Console.WriteLine("  -----------------------------------------------");
    }
}
static class TerminalUpdater
{
    public static async Task RunAsync(string? customPath = null)
    {
        string currentExePath = Environment.ProcessPath!;
        string localNewDir = Path.Combine(AppContext.BaseDirectory, "new");
        string searchPath = !string.IsNullOrWhiteSpace(customPath)
        ? customPath.Trim().Trim('"')
        : (Directory.Exists(localNewDir) ? localNewDir : @"C:\TORTTRACK\new");
        string? foundExe = null;
        if (Directory.Exists(searchPath))
        {
            foundExe = Directory.GetFiles(searchPath, "*.exe")
            .Where(f => !f.Equals(currentExePath, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(File.GetLastWriteTime)
            .FirstOrDefault();
        }
        else if (File.Exists(searchPath) && searchPath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            foundExe = searchPath;
        }
        if (foundExe == null)
        {
            ConsoleUI.Log("UPDATER", $"No new .exe found in: {searchPath}", ConsoleColor.Red);
            return;
        }
        ConsoleUI.Log("UPDATER", $"Found: {Path.GetFileName(foundExe)}. Updating...", ConsoleColor.Green);
        string tempNewExe = Path.Combine(Path.GetTempPath(), $"upd_{Guid.NewGuid()}.exe");
        string batPath = Path.Combine(Path.GetTempPath(), $"upd_{Guid.NewGuid()}.bat");
        File.Copy(foundExe, tempNewExe, overwrite: true);
        string batContent = $"""
@echo off
timeout /t 1 /nobreak > nul
move /y "{tempNewExe}" "{currentExePath}" > nul
start "" "{currentExePath}"
del "%~f0"
""";
        await File.WriteAllTextAsync(batPath, batContent);
        System.Diagnostics.Process.Start(new ProcessStartInfo
        {
            FileName = batPath,
            CreateNoWindow = true,
            UseShellExecute = false
        });
        Environment.Exit(0);
    }
}
class Program
{
    private const string AppVersion = "1.0.0"; 
    private const string ApplicationId = "YOUR DDP APPLICATION ID";  /* To update your application's ID via the Discord Developer Portal (DDP),
* you will need to enter the application's ID into the DRC. Afterward,
* run the following command in your terminal: '{"sdk":{"version":"10.0.405"}}' | Set-Content -Path ".\global.json" -Encoding UTF8; dotnet publish ".\Devstats\TORTTRACK-Public.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ".\TORTTRACK-Public"
* This makes it easier to launch the application—for instance,
* via a desktop shortcut.
* The location of the resulting file will be displayed in the terminal once the process is complete; alternatively, you can simply execute the file directly from within your code editor.*/
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = $"Status | DRP (v{AppVersion})";
        if (args.Length > 0 && args[0].Equals("update", StringComparison.OrdinalIgnoreCase))
        {
            string? source = args.Length > 1 ? args[1] : null;
            await TerminalUpdater.RunAsync(source);
            return;
        }
        ConsoleUI.Header();
        ConsoleUI.Log("VERSION", $"v{AppVersion}", ConsoleColor.Cyan);
        var client = new DiscordRpcClient(ApplicationId);
        var startTime = Timestamps.Now;
        string lastApplication = "";
        string lastWorkspace = "";
        string lastProject = "";
        bool connected = false;
        client.OnReady += (sender, e) =>
        {
            connected = true;
            ConsoleUI.Log(
            "RPC",
            "Successfully connected to Discord!",
            ConsoleColor.Green
            );
            ConsoleUI.Log(
            "USER",
            e.User.Username,
            ConsoleColor.Cyan
            );
            client.SetPresence(new RichPresence()
            {
                Details = "Track is running",
                State = "Waiting for application...",
                Timestamps = startTime
            });
        };
        client.OnError += (sender, e) =>
        {
            ConsoleUI.Log(
            "ERROR",
            e.Message,
            ConsoleColor.Red
            );
        };
        client.OnConnectionFailed += (sender, e) =>
        {
            ConsoleUI.Log(
            "RPC",
            "Connection failed!",
            ConsoleColor.Red
            );
        };
        try
        {
            ConsoleUI.Log(
            "SYSTEM",
            "Starting Track...",
            ConsoleColor.Yellow
            );
            client.Initialize();
            ConsoleUI.Log(
            "SYSTEM",
            "Waiting for Discord connection...",
            ConsoleColor.Yellow
            );
            for (int i = 0; i < 30 && !connected; i++)
                await Task.Delay(500);
            if (!connected)
            {
                ConsoleUI.Log(
                "ERROR",
                "Discord connection timeout.",
                ConsoleColor.Red
                );
                return;
            }
            Console.WriteLine();
            ConsoleUI.Log(
            "SYSTEM",
            "Application monitoring started.",
            ConsoleColor.Green
            );
            ConsoleUI.Log(
            "SYSTEM",
            "Press ESC to exit | Press U to update.",
            ConsoleColor.DarkYellow
            );
            Console.WriteLine();
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Escape)
                        break;
                    if (key.Key == ConsoleKey.U)
                    {
                        Console.WriteLine();
                        await TerminalUpdater.RunAsync();
                    }
                }
                SupportedApplication? detectedApp =
                ApplicationRegistry.DetectActiveApplication();
                if (detectedApp != null)
                {
                    string applicationName = detectedApp.Name;
                    string category = detectedApp.Category;
                    string imageKey = detectedApp.ImageKey;
                    string workspace =
                    ApplicationRegistry.GetWorkspace();
                    if (string.IsNullOrWhiteSpace(workspace))
                        workspace = "Working";
                    string projectName =
                    ProjectDetector.GetProject(
                    detectedApp,
                    workspace
                    );
                    string state = $"Working on: {projectName}";
                    if (state.Length > 128)
                        state = state.Substring(0, 128);
                    if (
                    lastApplication != applicationName ||
                    lastWorkspace != workspace ||
                    lastProject != projectName
                    )
                    {
                        ConsoleUI.ApplicationInfo(
                        applicationName,
                        category,
                        workspace,
                        projectName
                        );
                        lastApplication = applicationName;
                        lastWorkspace = workspace;
                        lastProject = projectName;
                    }
                    client.SetPresence(new RichPresence
                    {
                        Details = $"Developing in {applicationName}",
                        State = state,
                        Timestamps = startTime,
                        Assets = new Assets
                        {
                            LargeImageKey = imageKey,
                            LargeImageText =
                    $"{applicationName} | TORTTRACK"
                        },
                        Buttons = new DiscordRPC.Button[]
                    {
new DiscordRPC.Button
{
Label = "MY ACHIEVEMENTS",
Url = "https://github.com/tortsous"
}
                    }
                    });
                }
                else
                {
                    if (lastApplication != "")
                    {
                        client.ClearPresence();
                        ConsoleUI.Log(
                        "PRESENCE",
                        "No supported application detected.",
                        ConsoleColor.DarkYellow
                        );
                        lastApplication = "";
                        lastWorkspace = "";
                        lastProject = "";
                    }
                }
                await Task.Delay(1000);
            }
        }
        catch (Exception ex)
        {
            ConsoleUI.Log(
            "FATAL",
            ex.Message,
            ConsoleColor.Red
            );
        }
        finally
        {
            if (connected)
                client.ClearPresence();
            client.Dispose();
            Console.WriteLine();
            ConsoleUI.Log(
            "SYSTEM",
            "Track disconnected.",
            ConsoleColor.DarkGray
            );
            Console.WriteLine();
            Console.WriteLine("  Press any key to close...");
            Console.ReadKey(true);
        }
    }
}