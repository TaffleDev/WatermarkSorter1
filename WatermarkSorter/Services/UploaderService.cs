using System.IO;
using System.Text.Json;
using WatermarkSorter.Models;

namespace WatermarkSorter.Services;

// This service handles everything related to saving and loading
// uploader data. Think of it like a save/load system in a game.
public class UploaderService
{
    // The path to our JSON file — it sits right next to the .exe
    private readonly string _dataFilePath = "uploaders.json";

    // The list of all uploaders we currently have in memory
    public List<Uploader> Uploaders { get; private set; } = new List<Uploader>();

    // Constructor — runs when we create this service
    // Automatically loads any saved data from disk
    public UploaderService()
    {
        Load();
    }

    // Loads uploaders from the JSON file on disk
    // If no file exists yet (first run) it just starts with an empty list
    public void Load()
    {
        if (!File.Exists(_dataFilePath))
            return;

        string json = File.ReadAllText(_dataFilePath);
        Uploaders = JsonSerializer.Deserialize<List<Uploader>>(json) 
                    ?? new List<Uploader>();
    }

    // Saves the current uploaders list to the JSON file on disk
    public void Save()
    {
        // JsonSerializerOptions makes the JSON human-readable
        // so you can open the file in notepad and understand it
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(Uploaders, options);
        File.WriteAllText(_dataFilePath, json);
    }

    // Adds a brand new uploader and immediately saves
// Returns false if an uploader with that name already exists
    public bool AddUploader(Uploader uploader)
    {
        // Check if name already exists — ignore case so "test" and "Test" are the same
        if (Uploaders.Any(u => string.Equals(u.Name, uploader.Name, StringComparison.OrdinalIgnoreCase)))
            return false;

        Uploaders.Add(uploader);
        Save();
        return true;
    }

    // Removes an uploader by name and saves
    public void RemoveUploader(string name)
    {
        // Find the first match only and remove just that one
        var uploader = Uploaders.FirstOrDefault(u => u.Name == name);
        if (uploader != null)
        {
            Uploaders.Remove(uploader);
            Save();
        }
    }

    // Finds an uploader that owns a specific watermark text
    // Returns null if no match is found
    public Uploader? FindByWatermark(string watermarkText)
    {
        return Uploaders.FirstOrDefault(u => 
            u.Watermarks.Any(w => 
                string.Equals(w, watermarkText, StringComparison.OrdinalIgnoreCase)));
    }
    

    // Merges two uploaders into one
    // Combines their watermark lists and removes the old one
    public void MergeUploaders(string keepName, string removeName)
    {
        var keep = Uploaders.FirstOrDefault(u => u.Name == keepName);
        var remove = Uploaders.FirstOrDefault(u => u.Name == removeName);

        if (keep == null || remove == null)
            return;

        // Add all watermarks from the removed uploader into the kept one
        // Union makes sure we dont get duplicates
        keep.Watermarks = keep.Watermarks.Union(remove.Watermarks).ToList();

        // Remove the old uploader
        Uploaders.Remove(remove);

        Save();
    }
}