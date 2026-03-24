using System.Windows;
using System.Windows.Controls;
using System.Linq;
using WatermarkSorter.Models;
using WatermarkSorter.Services;

namespace WatermarkSorter.Views;

public partial class ManageUploadersWindow : Window
{
    private readonly UploaderService _uploaderService;

    public ManageUploadersWindow(UploaderService uploaderService)
    {
        InitializeComponent();

        // We pass the same UploaderService from the main window
        // so both windows are always looking at the same data
        _uploaderService = uploaderService;

        RefreshList();
    }

    // Updates the list display
    private void RefreshList(string filter = "")
    {
        var filtered = string.IsNullOrWhiteSpace(filter)
            ? _uploaderService.Uploaders
            : _uploaderService.Uploaders
                .Where(u => u.Name.ToLower().Contains(filter.ToLower()))
                .ToList();

        UploaderList.ItemsSource = null;
        UploaderList.ItemsSource = filtered;
    }

    // Filters the list as the user types
    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshList(SearchBox.Text);
    }

    // Opens the Add Uploader dialog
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

            RefreshList(SearchBox.Text);
        }
    }

    // Deletes an uploader
    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string name = (string)button.Tag;

        if (ConfirmDialog.Show(this, "Delete Uploader", $"Delete uploader '{name}'?", "Delete"))
        {
            _uploaderService.RemoveUploader(name);
            RefreshList(SearchBox.Text);
        }
    }

    // Placeholder for merge — we'll build this properly later
    private void Merge_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string name = (string)button.Tag;
        System.Diagnostics.Debug.WriteLine($"Merge clicked for {name}");
    }

    // Closes the window
    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
    
    // Fires when + Add Watermark is clicked
    private void AddWatermark_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string uploaderName = (string)button.Tag;

        var uploader = _uploaderService.Uploaders
            .FirstOrDefault(u => u.Name == uploaderName);

        if (uploader == null)
            return;

        // Simple input dialog — ask for the watermark text
        var dialog = new AddWatermarkDialog(uploaderName)
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.Result))
        {
            // Don't add duplicates
            if (uploader.Watermarks.Contains(dialog.Result))
            {
                MessageBox.Show("That watermark already exists for this uploader.",
                    "Duplicate", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            uploader.Watermarks.Add(dialog.Result);
            _uploaderService.Save();
            RefreshList(SearchBox.Text);
        }
    }

// Fires when ✕ is clicked on a watermark
    private void RemoveWatermark_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string watermark = (string)button.Tag;

        // Find which uploader owns this watermark
        var uploader = _uploaderService.Uploaders
            .FirstOrDefault(u => u.Watermarks.Contains(watermark));

        if (uploader == null)
            return;

        if (ConfirmDialog.Show(this, "Remove Watermark", 
                $"Remove watermark '{watermark}' from {uploader.Name}?", "Remove"))
        {
            uploader.Watermarks.Remove(watermark);
            _uploaderService.Save();
            RefreshList(SearchBox.Text);
        }
    }
}