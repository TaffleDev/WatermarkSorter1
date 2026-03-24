namespace WatermarkSorter.Models;

// Represents one line in our activity log
public class LogEntry
{
    // When this action happened
    public DateTime Timestamp { get; set; } = DateTime.Now;

    // What type of action it was
    public LogAction Action { get; set; }

    // The message to display — e.g. "video001.mp4 → GamerChannel"
    public string Message { get; set; } = string.Empty;
}

// The different types of actions we log
public enum LogAction
{
    Sorted,     // File was sorted successfully
    Unsorted,   // File went to the unsorted folder
    Merged,     // Two uploaders were merged
    Assigned,   // A watermark was manually assigned
    Failed      // Something went wrong
}