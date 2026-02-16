# 🚀 LazyLaunch

> **Be lazy, let it launch!** A Windows startup automation tool that makes it ridiculously easy to launch your apps and scripts on startup.

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4.svg)

---

## 🎯 How It Works

1. **Add Apps/Scripts** - Click "Add" and select `.exe` or `.ahk` files you want to launch on startup
2. **Enable/Disable** - Toggle items on/off without removing them from the list
3. **Apply Changes** - Click "Apply" to save your list and create a Windows startup shortcut
4. **Automatic Launch** - Next time you restart Windows (or click the shortcut), all enabled items launch silently

---

## 🚀 Getting Started

### Requirements
- Windows 10 or later
- .NET 8.0 Runtime ([Download here](https://dotnet.microsoft.com/download/dotnet/8.0))

### Installation

#### Option 1: Download Release
1. Go to [Releases](https://github.com/checon56/LazyLaunch/releases)
2. Download the latest `LazyLaunch.exe`
3. Run it!

#### Option 2: Build from Source
```bash
# Clone the repository
git clone https://github.com/checon56/LazyLaunch.git
cd LazyLaunch

# Build in Release mode
dotnet build -c Release

# Run
dotnet run -c Release
```

---

## 📖 Usage

### Adding Apps
1. Click **"Add"** button
2. Select your `.exe` or `.ahk` files (multi-select supported)
3. They appear in the list below

### Managing Items
- **Enable/Disable**: Select an item and click "Enable/Disable" to toggle it
- **Delete**: Select an item and click "Delete" to remove it permanently
- **Remove Shortcut**: Click "Remove" to delete the startup shortcut

### Applying Changes
1. Configure your list (add/remove/enable/disable)
2. Click **"Apply"** to:
   - Save your configuration
   - Create/update the startup shortcut in Windows Startup folder

### Running on Startup
- The startup shortcut will silently launch all enabled items
- A beautiful splash screen shows what's launching
- Everything closes automatically when done

---

## 📍 Where Files Are Saved

- **Config**: `%APPDATA%\AhkManager\config.json` - Your app list and settings
- **Shortcut**: `%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\LazyLaunch.lnk` - Windows startup shortcut

---

## 🛠️ Command-Line Arguments

```bash
# Normal mode - opens the GUI
LazyLaunch.exe

# Launcher mode - silently launches all enabled apps (used by startup shortcut)
LazyLaunch.exe --launcher
```

---

## 🐛 Troubleshooting

### Shortcut Not Creating
- Check if you have write permissions to the Startup folder
- Try running as Administrator
- Check the error message in the notification

---

## 🤝 Contributing

Contributions are welcome! Feel free to:
- Report bugs
- Suggest features
- Submit pull requests

---

## 📧 Support

Have questions or issues? Open an [GitHub Issue](https://github.com/checon56/LazyLaunch/issues) and I'll help! 🙌

---

**Made with ❤️ by lazy developers, for lazy developers** 🦥
Nah actually it's made with Claude, I don't know how to code. I just wanted an app to launch my autohotkeys scripts.
