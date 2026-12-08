using System.Windows;

namespace DropShot.ModManager;

public partial class PromptWindow : Window
{
    public string Value { get; private set; } = "";

    public PromptWindow(string title, string defaultValue)
    {
        InitializeComponent();
        Title = title;
        TitleText.Text = title;
        ValueBox.Text = defaultValue;
        ValueBox.SelectAll();
        ValueBox.Focus();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        Value = ValueBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(Value))
            return;
        DialogResult = true;
    }
}
