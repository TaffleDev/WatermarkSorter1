using System.IO;
using FuzzySharp;
using WatermarkSorter.Models;

namespace WatermarkSorter.Services;

// This service handles matching detected watermark text to an uploader
// and moving the video file into the correct folder
public class SortingService
{
    private readonly UploaderService _uploaderService;
    private readonly LogService _logService;

    // How similar two strings need to be to count as a match (0-100)
    // 80 means 80% similar — catches typos and slight OCR errors
    private const int FuzzyMatchThreshold = 80;

    public SortingService(UploaderService uploaderService, LogService logService)
    {
        _uploaderService = uploaderService;
        _logService = logService;
    }

    // Tries to find a matching uploader for a detected watermark text
    // First tries exact match, then fuzzy match
    // Returns null if no match found
    public Uploader? FindMatch(string detectedText)
    {
        if (string.IsNullOrWhiteSpace(detectedText))
            return null;

        // Clean up common OCR artifacts from TikTok watermarks
        // Remove @ symbol, "TikTok" text, and extra spaces
        string cleaned = detectedText
            .Replace("@", "")
            .Replace("TikTok", "")
            .Replace("tiktok", "")
            .Trim();

        // Try exact match with cleaned text
        var exactMatch = _uploaderService.FindByWatermark(cleaned);
        if (exactMatch != null)
            return exactMatch;

        // Also try with original text
        exactMatch = _uploaderService.FindByWatermark(detectedText);
        if (exactMatch != null)
            return exactMatch;

        // Try fuzzy match with cleaned text
        Uploader? bestMatch = null;
        int bestScore = 0;

        foreach (var uploader in _uploaderService.Uploaders)
        {
            foreach (var watermark in uploader.Watermarks)
            {
                int score = Fuzz.Ratio(
                    cleaned.ToLower(),
                    watermark.ToLower());

                if (score > bestScore && score >= FuzzyMatchThreshold)
                {
                    bestScore = score;
                    bestMatch = uploader;
                }
            }
        }

        return bestMatch;
    }

    // Moves a video file into the correct uploader folder
    // Returns true if successful
    public bool MoveVideoToFolder(VideoFile video, Uploader uploader)
    {
        try
        {
            // Make sure the destination folder exists
            // CreateDirectory does nothing if it already exists
            Directory.CreateDirectory(uploader.FolderPath);

            // Build the full destination path
            string destination = Path.Combine(uploader.FolderPath, video.FileName);

            // If a file with that name already exists in the destination
            // add a number to avoid overwriting it
            destination = GetUniqueFilePath(destination);

            // Move the file
            File.Move(video.FullPath, destination);

            // Log the action
            _logService.Add(LogAction.Sorted, 
                $"{video.FileName}  →  {uploader.Name}");

            return true;
        }
        catch (Exception ex)
        {
            // Log the failure
            _logService.Add(LogAction.Failed, 
                $"{video.FileName}  →  {ex.Message}");

            return false;
        }
    }

    // Moves a video to the unsorted folder
    public void MoveToUnsorted(VideoFile video, string unsortedFolderPath)
    {
        try
        {
            Directory.CreateDirectory(unsortedFolderPath);

            string destination = Path.Combine(unsortedFolderPath, video.FileName);
            destination = GetUniqueFilePath(destination);

            File.Move(video.FullPath, destination);

            _logService.Add(LogAction.Unsorted,
                $"{video.FileName}  →  /Unsorted");
        }
        catch (Exception ex)
        {
            _logService.Add(LogAction.Failed,
                $"{video.FileName}  →  {ex.Message}");
        }
    }

    // If a file already exists at the destination path
    // this adds a number to make it unique
    // e.g. video.mp4 becomes video(1).mp4, video(2).mp4 etc
    private string GetUniqueFilePath(string filePath)
    {
        if (!File.Exists(filePath))
            return filePath;

        string directory = Path.GetDirectoryName(filePath)!;
        string fileName = Path.GetFileNameWithoutExtension(filePath);
        string extension = Path.GetExtension(filePath);

        int counter = 1;
        string newPath;

        do
        {
            newPath = Path.Combine(directory, $"{fileName}({counter}){extension}");
            counter++;
        }
        while (File.Exists(newPath));

        return newPath;
    }
}