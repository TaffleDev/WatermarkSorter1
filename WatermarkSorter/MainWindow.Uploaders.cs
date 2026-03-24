using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using WatermarkSorter.Models;
using WatermarkSorter.Services;
using WatermarkSorter.Views;

namespace WatermarkSorter;

// This is still the same MainWindow class — partial means it's just
// split across multiple files. C# joins them together automatically.
public partial class MainWindow
{
    // Fires when the + New uploader button is clicked
    private void AddUploader_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddUploaderWindow
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true && dialog.Result != null)
        {
            bool added = _uploaderService.AddUploader(dialog.Result);

            if (!added)
            {
                MessageBox.Show("An uploader with that name already exists.",
                               "Duplicate Name",
                               MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            RefreshUploaderList();
        }
    }

    // Updates the uploader panel with the current list
    private void RefreshUploaderList()
    {
        UploaderListControl.ItemsSource = null;
        UploaderListControl.ItemsSource = _uploaderService.Uploaders;
    }

    // Fires when the search box text changes — filters the uploader list
    private void UploaderSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        string search = UploaderSearchBox.Text.ToLower();

        var filtered = string.IsNullOrWhiteSpace(search)
            ? _uploaderService.Uploaders
            : _uploaderService.Uploaders
                .Where(u => u.Name.ToLower().Contains(search))
                .ToList();

        UploaderListControl.ItemsSource = null;
        UploaderListControl.ItemsSource = filtered;
    }

    // Opens the full uploader manager window
    private void ManageUploaders_Click(object sender, RoutedEventArgs e)
    {
        var window = new ManageUploadersWindow(_uploaderService)
        {
            Owner = this
        };

        window.ShowDialog();
        RefreshUploaderList();
    }

    // Fires when the delete button is clicked on an uploader
    private void DeleteUploader_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string name = (string)button.Tag;

        if (ConfirmDialog.Show(this, "Delete Uploader", $"Delete uploader '{name}'?", "Delete"))
        {
            _uploaderService.RemoveUploader(name);
            RefreshUploaderList();
        }
    }
}