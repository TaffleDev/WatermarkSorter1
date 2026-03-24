namespace WatermarkSorter.Models;

// This class represents one uploader and all their data.
// Think of it like a data struct in C++ — it just holds information.
public class Uploader
{
    // The display name for this uploader — e.g. "GamerChannel"
    public string Name { get; set; } = string.Empty;

    // The full path to their folder on disk — e.g. "C:\Sorted\GamerChannel"
    public string FolderPath { get; set; } = string.Empty;

    // All the watermark texts that belong to this uploader
    // A List because they can have multiple — name changes, alt accounts etc
    public List<string> Watermarks { get; set; } = new List<string>();
}