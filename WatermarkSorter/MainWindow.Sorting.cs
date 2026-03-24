using System.Windows;
using WatermarkSorter.Models;
using WatermarkSorter.Services;
using WatermarkSorter.Views;

namespace WatermarkSorter;

public partial class MainWindow
{
    // Our services for sorting — created when sorting starts
    private OcrService? _ocrService;
    private SortingService? _sortingService;
    private WatermarkConfig _config = WatermarkConfig.Load();

    // Cancellation token — lets us stop sorting midway
    private CancellationTokenSource? _cancellationSource;

    // Fires when Start Sorting is clicked
    private async void StartSorting_Click(object sender, RoutedEventArgs e)
    {
        // Make sure we have videos to process
        if (_videoFiles.Count == 0)
        {
            MessageBox.Show("No videos loaded.", "Nothing to sort",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Make sure we have at least one uploader set up
        if (_uploaderService.Uploaders.Count == 0)
        {
            MessageBox.Show("No uploaders configured. Please add at least one uploader first.",
                "No Uploaders", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Set up services
        var platform = _config.GetCurrentPlatform();
        _ocrService = new OcrService(platform.OcrLanguage);
        _sortingService = new SortingService(_uploaderService, _logService);
        _cancellationSource = new CancellationTokenSource();

// Update UI to show we're running
        SetSortingState(true);

        try
        {
            await ProcessVideosAsync(_cancellationSource.Token);
        }
        catch (OperationCanceledException)
        {
            _logService.Add(LogAction.Failed, "Sorting cancelled by user");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error during sorting:\n\n{ex.Message}\n\n{ex.StackTrace}", 
                "Sorting Error",
                MessageBoxButton.OK, 
                MessageBoxImage.Error);
        }
    }

    // Processes all waiting videos one by one
    private async Task ProcessVideosAsync(CancellationToken token)
    {
        var extractor = new FrameExtractorService();

        // Only process videos that are waiting — skip already sorted ones
        var toProcess = _videoFiles
            .Where(v => v.Status == VideoStatus.Waiting)
            .ToList();

        foreach (var video in toProcess)
        {
            // Check if cancelled
            token.ThrowIfCancellationRequested();

            // Update status to Reading
            video.Status = VideoStatus.Reading;
            video.Progress = 10;

            // Run the OCR on a background thread so the UI doesn't freeze
            // This is like running something in a coroutine in Unity
            string detectedText = await Task.Run(() =>
            {
                try
                {
                    var frames = extractor.ExtractFrames(video.FullPath);

                    if (frames.Count == 0)
                        return string.Empty;

                    video.Progress = 40;

                    var platform = _config.GetCurrentPlatform();
                    return _ocrService!.ReadTextFromFrames(
                        frames,
                        platform.Regions,
                        extractor);
                }
                catch (Exception ex)
                {
                    // Log the error so we can see what went wrong
                    System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"STACK: {ex.StackTrace}");
                    return string.Empty;
                }
            });

            // Update the detected watermark in the UI
            video.DetectedWatermark = detectedText;
            video.Progress = 70;

            // TEMPORARY DEBUG — remove this later
            System.Diagnostics.Debug.WriteLine($"OCR READ: '{detectedText}'");
            
            
            // Try to find a matching uploader
            var match = _sortingService!.FindMatch(detectedText);

            if (match != null)
            {
                // We found a match — move the file
                video.Status = VideoStatus.Sorting;
                video.MatchedUploader = match;
                video.Progress = 90;

                bool success = _sortingService.MoveVideoToFolder(video, match);

                video.Status = success ? VideoStatus.Sorted : VideoStatus.Failed;
                video.Progress = 100;
            }
            else
            {
                // No match found — move to unsorted folder
                video.Status = VideoStatus.Unknown;
                video.Progress = 100;

                _sortingService.MoveToUnsorted(video, _config.UnsortedFolderPath);
            }

            // Refresh UI after each video
            UpdateLogDisplay();
        }

        // Update status bar when done
        int sorted = _videoFiles.Count(v => v.Status == VideoStatus.Sorted);
        int unknown = _videoFiles.Count(v => v.Status == VideoStatus.Unknown);
        int failed = _videoFiles.Count(v => v.Status == VideoStatus.Failed);
        StatusBarText.Text = $"Done — {sorted} sorted · {unknown} unknown · {failed} failed";
    }

    // Fires when Cancel is clicked
    private void CancelSorting_Click(object sender, RoutedEventArgs e)
    {
        _cancellationSource?.Cancel();
    }

    // Updates the activity log display
    private void UpdateLogDisplay()
    {
        LogItemsControl.ItemsSource = null;
        LogItemsControl.ItemsSource = _logService.Entries;

        // Auto scroll to the bottom
        LogScrollViewer.ScrollToBottom();
    }

    // Toggles UI elements on/off during sorting
    private void SetSortingState(bool isSorting)
    {
        // Disable start button while sorting
        // Enable cancel button while sorting
    }

    // Opens the output folder in Windows Explorer
    private void OpenOutputFolder_Click(object sender, RoutedEventArgs e)
    {
        string path = _config.UnsortedFolderPath;

        if (System.IO.Directory.Exists(path))
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
        else
        {
            MessageBox.Show("Output folder doesn't exist yet — it will be created when sorting runs.",
                "Folder Not Found", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
    
    // Opens the settings window
    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_config)
        {
            Owner = this
        };

        if (window.ShowDialog() == true)
        {
            // Reload config in case anything changed
            _config = WatermarkConfig.Load();
        }
    }
}