using System.Windows;

namespace ProjectManager.UI;

public partial class InputDialog : Window
{
    public string Value { get; set; } = string.Empty;

    public InputDialog(string title, string prompt, string defaultValue)
    {
        InitializeComponent();
        Title = title;
        PromptText.Text = prompt;
        Value = defaultValue;
        InputBox.Text = defaultValue;
        InputBox.Focus();
        InputBox.SelectAll();
        DataContext = this;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        Value = InputBox.Text;
        DialogResult = true;
    }
}
