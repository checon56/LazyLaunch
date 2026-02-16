using LazyLaunch.Models;
using LazyLaunch.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace LazyLaunch.ViewModels;

public sealed class MainViewModel
{
    private readonly ConfigService _config = new();

    public ObservableCollection<LaunchItem> Items { get; } = new();

    public LaunchItem? SelectedItem { get; set; }

    public async Task InitializeAsync()
    {
        var loaded = await _config.LoadAsync();
        Items.Clear();
        foreach (var item in loaded)
            Items.Add(item);
    }

    public async Task AddAsync()
    {
        var ofd = new OpenFileDialog
        {
            Title = "Adicionar app",
            Filter = "Ahk & Exe (*.ahk;*.exe)|*.ahk;*.exe|All Files (*.*)|*.*",
            Multiselect = true
        };

        if (ofd.ShowDialog() != true) return;

        foreach (var file in ofd.FileNames)
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            var type = ext == ".ahk" ? LaunchItemType.Ahk : LaunchItemType.Exe;

            // Evita duplicar
            if (Items.Any(i => string.Equals(i.Path, file, StringComparison.OrdinalIgnoreCase)))
                continue;

            Items.Add(new LaunchItem { Path = file, Enabled = true, Type = type });
        }

        await _config.SaveAsync(Items);
    }

    public async Task DeleteAsync()
    {
        if (SelectedItem is null) return;

        Items.Remove(SelectedItem);
        SelectedItem = null;

        await _config.SaveAsync(Items);
    }

    public async Task ToggleEnableAsync()
    {
        if (SelectedItem is null) return;

        SelectedItem.Enabled = !SelectedItem.Enabled;
        await _config.SaveAsync(Items);
    }

    public async Task EditArgumentsAsync()
    {
        if (SelectedItem is null) return;

        var dialog = new ArgumentsDialog { Owner = System.Windows.Application.Current.MainWindow };
        dialog.Arguments = SelectedItem.Arguments;
        
        if (dialog.ShowDialog() == true)
        {
            SelectedItem.Arguments = dialog.Arguments;
            await _config.SaveAsync(Items);
        }
    }

    public async Task ApplyAsync()
    {
        await _config.SaveAsync(Items);
        
        try
        {
            ShortcutService.CreateLauncherShortcut();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao criar shortcut: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public bool ShortcutExists()
    {
        return File.Exists(ShortcutService.GetShortcutPath());
    }

    public async Task RemoveShortcutAsync()
    {
        try
        {
            string shortcutPath = ShortcutService.GetShortcutPath();
            if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao remover shortcut: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
