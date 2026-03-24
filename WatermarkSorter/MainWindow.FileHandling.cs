using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using WatermarkSorter.Models;
using WatermarkSorter.Views;
using System.Collections.ObjectModel;


namespace WatermarkSorter;

public partial class MainWindow
{
    
    // Toggles the log panel open and closed
    private bool _logExpanded = false;
    private void LogHeader_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        _logExpanded = !_logExpanded;

        // Instead of expanding downward, we shrink the video list row upward
        MasterGrid.RowDefinitions[3].Height = _logExpanded
            ? new GridLength(200)
            : new GridLength(28);

        LogToggleArrow.Text = _logExpanded ? "▼" : "▲";
    }
    
    
    // Fires when the user drags files over the drop zone
    private void DropZone_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
            e.Effects = DragDropEffects.Copy;
        else
            e.Effects = DragDropEffects.None;

        e.Handled = true;
    }

    // Fires when the user actually drops files onto the drop zone
    private void DropZone_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            return;

        string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
        AddFilesToList(files);
    }

    // Fires when the Browse Files button is clicked
    private void BrowseFiles_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov;*.wmv;*.flv|All Files|*.*",
            Title = "Select Videos"
        };

        if (dialog.ShowDialog() == true)
            AddFilesToList(dialog.FileNames);
    }

    // Takes an array of file paths and adds them to the video list
    private void AddFilesToList(string[] filePaths)
    {
        foreach (string path in filePaths)
        {
            // Skip files already in the list
            if (_videoFiles.Any(v => v.FullPath == path))
                continue;

            var videoFile = new VideoFile
            {
                FileName = Path.GetFileName(path),
                FullPath = path,
                Status = VideoStatus.Waiting,
                Progress = 0
            };

            _videoFiles.Add(videoFile);
        }

        RefreshVideoList();
    }

    // Updates the video list display
    private void RefreshVideoList()
    {
        // Only set ItemsSource once — ObservableCollection handles updates automatically
        if (VideoListView.ItemsSource == null)
            VideoListView.ItemsSource = _videoFiles;

        int total = _videoFiles.Count;
        int sorted = _videoFiles.Count(v => v.Status == VideoStatus.Sorted);
        int unknown = _videoFiles.Count(v => v.Status == VideoStatus.Unknown);

        StatusBarText.Text = total == 0 
            ? "No videos loaded" 
            : $"{total} loaded · {sorted} sorted · {unknown} unknown";
    }
    
    // Fires when the user double clicks a video row — opens it in default media player
    private void VideoList_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (VideoListView.SelectedItem is VideoFile video)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(video.FullPath)
            {
                UseShellExecute = true
            });
        }
    }
    
    // Clears the entire video list
    private void ClearList_Click(object sender, RoutedEventArgs e)
    {
        if (_videoFiles.Count == 0)
            return;

        if (ConfirmDialog.Show(this, "Clear List", "Clear all videos from the list?", "Clear"))
        {
            _videoFiles.Clear();
            RefreshVideoList();
        }
    }

    // Removes selected videos when right click → Remove is clicked
    private void RemoveVideo_Click(object sender, RoutedEventArgs e)
    {
        RemoveSelectedVideos();
    }

    // Removes selected videos when Delete key is pressed
    private void VideoList_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Delete)
            RemoveSelectedVideos();
    }

    // Shared logic for removing selected videos from the list
    private void RemoveSelectedVideos()
    {
        // Get all selected items cast to VideoFile
        var selected = VideoListView.SelectedItems
            .Cast<VideoFile>()
            .ToList();

        if (selected.Count == 0)
            return;

        foreach (var video in selected)
            _videoFiles.Remove(video);

        RefreshVideoList();
    }
}