using System.Windows;
using WatermarkSorter.Services;
using WatermarkSorter.Views;
using System.Windows.Controls;
using Microsoft.Win32;
using WatermarkSorter.Models;
using System.Collections.ObjectModel;


using WatermarkSorter.Services;

namespace WatermarkSorter;

public partial class MainWindow : Window
{
    // Our two services — created once when the window opens
    // and used throughout the whole app
    private readonly UploaderService _uploaderService;
    private readonly LogService _logService;

    // The list of all video files currently loaded
    private readonly ObservableCollection<VideoFile> _videoFiles = new ObservableCollection<VideoFile>();
    
    
    public MainWindow()
    {
        InitializeComponent();

        // Create the services
        _uploaderService = new UploaderService();
        _logService = new LogService();
        
        // Load existing uploaders into the UI on startup
        RefreshUploaderList();
    }
    

    
}