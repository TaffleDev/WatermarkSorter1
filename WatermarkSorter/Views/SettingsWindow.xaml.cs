using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using WatermarkSorter.Models;
using System.Linq;


namespace WatermarkSorter.Views;

public partial class SettingsWindow : Window
{
    private readonly WatermarkConfig _config;

    public SettingsWindow(WatermarkConfig config)
    {
        InitializeComponent();
        _config = config;
        LoadSettings();
    }

    // Loads current config values into the UI
    private void LoadSettings()
    {
        UnsortedFolderBox.Text = _config.UnsortedFolderPath;
        FuzzySlider.Value = _config.FuzzyThreshold;
        ThresholdLabel.Text = $"{_config.FuzzyThreshold}%";

        // Select the correct platform radio button
        TikTokRadio.IsChecked = _config.SelectedPlatform == "TikTok";
    }

    // Updates the threshold label as the slider moves
    private void FuzzySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ThresholdLabel != null)
            ThresholdLabel.Text = $"{(int)FuzzySlider.Value}%";
    }

    // Opens a folder browser for the unsorted folder
    private void BrowseUnsorted_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Select folder for unsorted videos"
        };

        if (dialog.ShowDialog() == true)
            UnsortedFolderBox.Text = dialog.FolderName;
    }

    // Saves settings and closes
    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _config.UnsortedFolderPath = UnsortedFolderBox.Text;
        _config.FuzzyThreshold = (int)FuzzySlider.Value;
        _config.SelectedPlatform = TikTokRadio.IsChecked == true ? "TikTok" : "TikTok";

        _config.Save();
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}