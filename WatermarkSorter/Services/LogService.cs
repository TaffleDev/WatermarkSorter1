using System.IO;
using WatermarkSorter.Models;

namespace WatermarkSorter.Services;

// This service handles writing to our activity log.
// It keeps a log in memory for the UI to display,
// and also writes every entry to a plain text file on disk.
public class LogService
{
    // The path to the log file — sits next to the .exe just like the JSON
    private readonly string _logFilePath = "watermarksorter.log";

    // The in-memory list of log entries — this is what the UI reads from
    public List<LogEntry> Entries { get; private set; } = new List<LogEntry>();

    // This is an event — think of it like a Unity event/delegate.
    // The UI will subscribe to this so it knows when to refresh
    // the log display whenever a new entry is added.
    public event Action? LogUpdated;

    // Adds a new entry to both the in-memory list and the file on disk
    public void Add(LogAction action, string message)
    {
        // Create the new log entry
        var entry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Action = action,
            Message = message
        };

        // Add it to our in-memory list
        Entries.Add(entry);

        // Write it to the log file on disk
        // AppendAllText adds to the end of the file without overwriting it
        string line = $"[{entry.Timestamp:HH:mm:ss}]  {entry.Action,-10}  {entry.Message}";
        File.AppendAllText(_logFilePath, line + Environment.NewLine);

        // Fire the event to tell the UI a new entry arrived
        LogUpdated?.Invoke();
    }
}