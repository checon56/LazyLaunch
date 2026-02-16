using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace LazyLaunch;

public partial class SplashScreen : Window
{
    private DispatcherTimer _closeTimer = new();

    public SplashScreen()
    {
        InitializeComponent();
        Loaded += (_, __) => PositionAtBottomLeft();
    }

    private void PositionAtBottomLeft()
    {
        // Get the work area (excludes taskbar)
        var workArea = SystemParameters.WorkArea;
        
        // Position at bottom-RIGHT with 20px margin
        Left = workArea.Right - Width - 20;
        Top = workArea.Bottom - Height - 20;
    }

    public void UpdateStatus(string appName)
    {
        StatusText.Text = $"Launching {appName}";
    }

    public void MarkComplete()
    {
        StatusText.Text = "Everything done ✓";

        // Close after 4 seconds
        _closeTimer.Interval = TimeSpan.FromSeconds(4);
        _closeTimer.Tick += (_, __) =>
        {
            _closeTimer.Stop();
            Close();
        };
        _closeTimer.Start();
    }
}
