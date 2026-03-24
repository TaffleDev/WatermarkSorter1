using System.Windows;

namespace WatermarkSorter.Views;

public partial class AddWatermarkDialog : Window
{
    // The watermark text the user typed
    public string Result { get; private set; } = string.Empty;

    public AddWatermarkDialog(string uploaderName)
    {
        InitializeComponent();
        InstructionText.Text = $"Enter the watermark text that appears on {uploaderName}'s videos:";
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(WatermarkTextBox.Text))
        {
            MessageBox.Show("Please enter a watermark text.",
                "Missing Text",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        Result = WatermarkTextBox.Text.Trim().ToLower();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}