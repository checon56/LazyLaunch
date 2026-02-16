using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LazyLaunch.Models;

public enum LaunchItemType { Ahk, Exe }

public sealed class LaunchItem
{
    public string Path { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public LaunchItemType Type { get; set; }
    public string Arguments { get; set; } = "";

    public string DisplayName => System.IO.Path.GetFileName(Path);
}

