using System.IO;
using System.Text.Json;
using WatermarkSorter.Models;

namespace WatermarkSorter;

public class WatermarkConfig
{
    // The selected platform name — saved to config.json
    public string SelectedPlatform { get; set; } = "TikTok";

    // Where to put videos that couldn't be matched
    public string UnsortedFolderPath { get; set; } = "Unsorted";

    // Fuzzy match threshold
    public int FuzzyThreshold { get; set; } = 80;

    // Returns the full config for the currently selected platform
    // Looks it up from the hardcoded list in PlatformConfig
    public PlatformConfig GetCurrentPlatform()
    {
        return PlatformConfig.AllPlatforms
                   .FirstOrDefault(p => p.Name == SelectedPlatform)
               ?? PlatformConfig.AllPlatforms.First();
    }

    private static readonly string ConfigPath = "config.json";

    public static WatermarkConfig Load()
    {
        if (!File.Exists(ConfigPath))
            return new WatermarkConfig();

        string json = File.ReadAllText(ConfigPath);
        return JsonSerializer.Deserialize<WatermarkConfig>(json)
               ?? new WatermarkConfig();
    }

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(this, options);
        File.WriteAllText(ConfigPath, json);
    }
}