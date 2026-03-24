using System.ComponentModel;

namespace WatermarkSorter.Models;

// INotifyPropertyChanged tells WPF to update the UI 
// whenever a property changes — like a reactive variable
public class VideoFile : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public string FileName { get; set; } = string.Empty;
    public string FullPath { get; set; } = string.Empty;

    private string _detectedWatermark = string.Empty;
    public string DetectedWatermark
    {
        get => _detectedWatermark;
        set { _detectedWatermark = value; OnPropertyChanged(nameof(DetectedWatermark)); }
    }

    private Uploader? _matchedUploader;
    public Uploader? MatchedUploader
    {
        get => _matchedUploader;
        set { _matchedUploader = value; OnPropertyChanged(nameof(MatchedUploader)); }
    }

    private VideoStatus _status = VideoStatus.Waiting;
    public VideoStatus Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(nameof(Status)); }
    }

    private int _progress;
    public int Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(nameof(Progress)); }
    }
}

public enum VideoStatus
{
    Waiting,
    Reading,
    Sorting,
    Sorted,
    Unknown,
    Failed
}