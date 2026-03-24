using System.Windows;
using Microsoft.Win32;
using WatermarkSorter.Models;

namespace WatermarkSorter.Views;

public partial class AddUploaderWindow : Window
{
    // This is the uploader that gets created when the user hits Save
    // The calling code will read this to get the result
    public Uploader? Result { get; private set; }

    public AddUploaderWindow()
    {
        InitializeComponent();
    }

    // Opens a folder browser dialog so the user can pick an output folder
    private void BrowseFolder_Click(object sender, RoutedEventArgs e)
    {
        // OpenFolderDialog lets the user pick a folder from their system
        var dialog = new OpenFolderDialog
        {
            Title = "Select output folder for this uploader"
        };

        if (dialog.ShowDialog() == true)
            FolderTextBox.Text = dialog.FolderName;
    }

    // Fires when Save is clicked
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        // Make sure they actually typed a name
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Please enter an uploader name.", 
                          "Missing Name", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Warning);
            return;
        }

        // Make sure they picked a folder
        if (string.IsNullOrWhiteSpace(FolderTextBox.Text))
        {
            MessageBox.Show("Please select an output folder.", 
                          "Missing Folder", 
                          MessageBoxButton.OK, 
                          MessageBoxImage.Warning);
            return;
        }

        // Build the result uploader object
        Result = new Uploader
        {
            Name = NameTextBox.Text.Trim(),
            FolderPath = FolderTextBox.Text.Trim(),
            Watermarks = new List<string>()
        };

        // DialogResult = true tells the caller that Save was clicked
        DialogResult = true;
        Close();
    }

    // Fires when Cancel is clicked — just closes the dialog
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}