using System.IO;
using OpenCvSharp;
using Tesseract;
using WatermarkSorter.Models;


namespace WatermarkSorter.Services;

// This service takes an image (a frame from a video)
// and reads any text it finds in it using Tesseract OCR
public class OcrService : IDisposable
{
    private readonly TesseractEngine _engine;

    // Constructor — sets up the Tesseract engine once
    // We only create it once and reuse it for all videos
    // because it's expensive to create
    public OcrService(string language = "eng+jpn")
    {
        _engine = new TesseractEngine("tessdata", language, EngineMode.Default);
        _engine.SetVariable("tessedit_char_whitelist",
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_.-@ ");
    }

    // Reads text from a Mat (OpenCV image)
    // Returns the detected text or empty string if nothing found
    public string ReadText(Mat image)
    {
        // Convert the OpenCV Mat to a byte array that Tesseract can read
        // We encode it as PNG in memory — no file writing needed
        byte[] imageBytes = image.ToBytes(".png");

        // Load the image into Tesseract
        using var pix = Pix.LoadFromMemory(imageBytes);
        using var page = _engine.Process(pix);

        // GetText() returns the raw OCR result
        string text = page.GetText();

        // Clean it up — remove newlines, extra spaces etc
        return CleanText(text);
    }

    // Reads text from multiple frames and returns the most common result
    // This makes detection much more reliable — if 3 out of 5 frames
    // agree on the same watermark text, that's almost certainly correct
    // Reads text from multiple frames across multiple regions
// Returns the most commonly detected non-empty result
    public string ReadTextFromFrames(List<Mat> frames,
        List<WatermarkRegion> regions,
        FrameExtractorService extractor)
    {
        var results = new List<string>();

        foreach (var frame in frames)
        {
            foreach (var region in regions)
            {
                var cropped = extractor.CropRegion(frame, region);

                // TEMPORARY debug save
                string debugPath = $"debug_{region.Label}_{DateTime.Now.Ticks}.png";
                cropped.SaveImage(debugPath);

                var prepared = extractor.PrepareForOcr(cropped);
                string text = ReadText(prepared);

                if (!string.IsNullOrWhiteSpace(text))
                    results.Add(text);
            }
        }

        if (results.Count == 0)
            return string.Empty;

        return results
            .GroupBy(r => r)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;
    }

    // Cleans up raw OCR output
    private string CleanText(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        // Remove newlines, carriage returns and trim whitespace
        return text
            .Replace("\n", " ")
            .Replace("\r", "")
            .Trim();
    }

    // IDisposable pattern — cleans up the Tesseract engine when we're done
    // This is like a destructor in C++ — frees unmanaged resources
    public void Dispose()
    {
        _engine.Dispose();
    }
}