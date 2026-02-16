using System.Windows;

namespace LazyLaunch;

public partial class ArgumentsDialog : Window
{
    public ArgumentsDialog()
    {
        InitializeComponent();

        BtnOK.Click += (_, __) =>
        {
            Arguments = ArgumentsTextBox.Text;
            DialogResult = true;
            Close();
        };

        BtnCancel.Click += (_, __) =>
        {
            DialogResult = false;
            Close();
        };

        Loaded += (_, __) =>
        {
            ArgumentsTextBox.Text = Arguments;
            ArgumentsTextBox.Focus();
        };
    }

    public string Arguments { get; set; } = "";
}
