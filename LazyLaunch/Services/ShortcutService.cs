using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LazyLaunch.Services;

public static class ShortcutService
{
    public static string GetShortcutPath()
    {
        // Tenta obter a pasta de inicialização
        string startupPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            "LazyLaunch.lnk"
        );

        // Se a pasta de inicialização existir, use-a; caso contrário, use a área de trabalho
        if (Directory.Exists(Path.GetDirectoryName(startupPath)))
        {
            return startupPath;
        }

        // Retorno para a área de trabalho
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "LazyLaunch.lnk"
        );
    }

    public static void CreateLauncherShortcut()
    {
        string shortcutPath = GetShortcutPath();
        // Get the actual EXE path from the running process, not the assembly
        string exePath = Process.GetCurrentProcess().MainModule?.FileName 
            ?? throw new InvalidOperationException("Could not determine executable path.");

        // Cria .lnk usando WScript.Shell (COM)
        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException("WScript.Shell não disponível.");

        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);

        shortcut.TargetPath = exePath;
        shortcut.Arguments = "--launcher";
        shortcut.WorkingDirectory = Path.GetDirectoryName(exePath);
        shortcut.WindowStyle = 7; // minimizado / normal (7 geralmente ok)
        shortcut.Description = "LazyLaunch";
        shortcut.Save();
    }
}

