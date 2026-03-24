using System.Windows;

namespace WatermarkSorter.Views;

public partial class ConfirmDialog : Window
{
    // Static helper method so we can call it in one line from anywhere
    // like: ConfirmDialog.Show(this, "Delete?", "Are you sure?")
    public static bool Show(Window owner, string title, string message, 
        string confirmText = "Confirm")
    {
        var dialog = new ConfirmDialog(title, message, confirmText)
        {
            Owner = owner
        };
        return dialog.ShowDialog() == true;
    }

    public ConfirmDialog(string title, string message, string confirmText = "Confirm")
    {
        InitializeComponent();
        TitleText.Text = title;
        MessageText.Text = message;
        ConfirmButton.Content = confirmText;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}