using LazyLaunch.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LazyLaunch.Services;

public sealed class ConfigService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public string ConfigPath { get; }

    public ConfigService()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LazyLaunch"
        );
        Directory.CreateDirectory(dir);
        ConfigPath = Path.Combine(dir, "config.json");
    }

    public async Task<List<LaunchItem>> LoadAsync()
    {
        if (!File.Exists(ConfigPath))
            return [];

        var json = await File.ReadAllTextAsync(ConfigPath);
        return JsonSerializer.Deserialize<List<LaunchItem>>(json, _jsonOptions) ?? [];
    }

    public async Task SaveAsync(IEnumerable<LaunchItem> items)
    {
        var json = JsonSerializer.Serialize(items, _jsonOptions);
        await File.WriteAllTextAsync(ConfigPath, json);
    }
}
