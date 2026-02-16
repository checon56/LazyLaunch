using LazyLaunch.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Animation;

namespace LazyLaunch;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();

        Loaded += async (_, __) =>
        {
            await _vm.InitializeAsync();
            List.ItemsSource = _vm.Items;
        };

        List.SelectionChanged += (_, __) =>
        {
            _vm.SelectedItem = List.SelectedItem as Models.LaunchItem;
        };

        List.MouseDoubleClick += async (_, __) => await _vm.EditArgumentsAsync();

        BtnAdd.Click += async (_, __) => await _vm.AddAsync();
        BtnDelete.Click += async (_, __) => await _vm.DeleteAsync();
        BtnEnable.Click += async (_, __) =>
        {
            await _vm.ToggleEnableAsync();
            List.Items.Refresh();
        };
        BtnArguments.Click += async (_, __) =>
        {
            await _vm.EditArgumentsAsync();
            List.Items.Refresh();
        };
        BtnApply.Click += async (_, __) =>
        {
            await _vm.ApplyAsync();
            ShowNotification("Changes applied!\nShortcut created at Startup folder", AccentColor: true);
        };
        BtnRemove.Click += async (_, __) =>
        {
            await _vm.RemoveShortcutAsync();
            ShowNotification("Shortcut removed from Startup folder!", AccentColor: false);
        };

        Closing += async (_, e) =>
        {
            if (!_vm.ShortcutExists())
            {
                MessageBoxResult result = MessageBox.Show(
                    "The launcher shortcut hasn't been created yet.\nDo you want to create it before closing?",
                    "Shortcut Not Created",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    e.Cancel = true;
                    await _vm.ApplyAsync();
                    ShowNotification("Changes applied!\nShortcut created at Startup folder", AccentColor: true);
                }
            }
        };
    }

    private void ShowNotification(string message, bool AccentColor = true)
    {
        NotificationText.Text = message;
        NotificationBorder.Opacity = 0;

        // Set color based on notification type
        if (AccentColor)
        {
            NotificationBorder.Background = new SolidColorBrush(Color.FromArgb(255, 0, 128, 0)); // Green
        }
        else
        {
            NotificationBorder.Background = (System.Windows.Media.Brush)FindResource("AccentBrush"); // Blue
        }

        NotificationText.Foreground = new SolidColorBrush(Colors.White);

        // Fade in
        DoubleAnimation fadeIn = new()
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        NotificationBorder.BeginAnimation(OpacityProperty, fadeIn);

        // Fade out after 3 seconds
        Task.Delay(3000).ContinueWith(_ =>
        {
            Dispatcher.Invoke(() =>
            {
                DoubleAnimation fadeOut = new()
                {
                    From = 1,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
                };

                NotificationBorder.BeginAnimation(OpacityProperty, fadeOut);
            });
        });
    }
}
