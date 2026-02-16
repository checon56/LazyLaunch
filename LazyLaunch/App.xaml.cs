using LazyLaunch.Services;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace LazyLaunch
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            // Check if launched with --launcher argument
            if (e.Args.Contains("--launcher"))
            {
                // Show splash screen and launch enabled items
                var splash = new SplashScreen();
                splash.Show();

                await LaunchEnabledItems(splash);
                splash.MarkComplete();
                
                // Don't show main window, just close after splash
                Shutdown(0);
                return;
            }

            // Normal startup - show main window
            MainWindow = new MainWindow();
            MainWindow.Show();
        }

        private async Task LaunchEnabledItems(SplashScreen splash)
        {
            var configService = new ConfigService();
            var items = await configService.LoadAsync();

            foreach (var item in items.Where(i => i.Enabled))
            {
                try
                {
                    splash.UpdateStatus(item.DisplayName);
                    
                    var processInfo = new ProcessStartInfo
                    {
                        FileName = item.Path,
                        UseShellExecute = true,
                        WorkingDirectory = Path.GetDirectoryName(item.Path),
                        Arguments = item.Arguments
                    };

                    Process.Start(processInfo);
                    
                    // Small delay to let the app start
                    await Task.Delay(500);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro ao iniciar {item.DisplayName}: {ex.Message}");
                }
            }
        }
    }

}
