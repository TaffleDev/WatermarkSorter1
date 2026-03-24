using OpenCvSharp;
using WatermarkSorter.Models;


namespace WatermarkSorter.Services;

// This service is responsible for opening a video file and
// pulling out individual frames as images.
// Think of a video as just a long sequence of images played fast —
// we're just grabbing a few of those images to scan for watermarks.
public class FrameExtractorService
{
    // How many frames we grab per video
    // We don't need many — watermarks are static so 5 is plenty
    private const int FramesToCapture = 5;

    // Extracts frames from a video file and returns them as a list of Mat objects
    // Mat is OpenCV's image format — think of it like a 2D array of pixels
    public List<Mat> ExtractFrames(string videoPath)
    {
        var frames = new List<Mat>();

        // VideoCapture opens the video file — like pressing play but in code
        using var capture = new VideoCapture(videoPath);

        // If the file couldn't be opened, return empty list
        if (!capture.IsOpened())
            return frames;

        // Get the total number of frames in the video
        int totalFrames = (int)capture.Get(VideoCaptureProperties.FrameCount);

        // If the video is empty or unreadable return empty list
        if (totalFrames <= 0)
            return frames;

        // Calculate which frame positions to grab
        // We spread them evenly across the video
        // e.g. for a 1000 frame video we grab frames at 100, 300, 500, 700, 900
        for (int i = 1; i <= FramesToCapture; i++)
        {
            // Calculate position as a fraction of total frames
            int framePosition = (int)((float)i / (FramesToCapture + 1) * totalFrames);

            // Seek to that position in the video
            capture.Set(VideoCaptureProperties.PosFrames, framePosition);

            // Read the frame into a Mat
            var frame = new Mat();
            bool success = capture.Read(frame);

            // Only add it if we actually got a frame
            if (success && !frame.Empty())
                frames.Add(frame.Clone());
        }

        return frames;
    }

    // Crops a region out of a frame — this is how we isolate the watermark area
    // x, y = top left corner of the crop region
    // width, height = size of the crop region
    // All values are in pixels
    // Crops a region using percentage values (0.0 to 1.0)
// This works on any video resolution
    public Mat CropRegion(Mat frame, WatermarkRegion region)
    {
        int x = (int)(frame.Width * region.XPercent);
        int y = (int)(frame.Height * region.YPercent);
        int width = (int)(frame.Width * region.WidthPercent);
        int height = (int)(frame.Height * region.HeightPercent);

        // Make sure we don't go outside the frame
        x = Math.Clamp(x, 0, frame.Width - 1);
        y = Math.Clamp(y, 0, frame.Height - 1);
        width = Math.Clamp(width, 1, frame.Width - x);
        height = Math.Clamp(height, 1, frame.Height - y);

        var regionRect = new Rect(x, y, width, height);
        return new Mat(frame, regionRect);
    }

    // Prepares a frame for OCR by converting it to greyscale
    // and boosting contrast — this makes text much easier to read
    public Mat PrepareForOcr(Mat frame)
    {
        var processed = new Mat();

        // Convert to greyscale
        Cv2.CvtColor(frame, processed, ColorConversionCodes.BGR2GRAY);

        // Scale UP only if too small, scale DOWN if too large
        // Tesseract works best with text around 30-50px tall
        // Keep it under 1000px wide to avoid the "too large" error
        double scale = 1.0;

        if (processed.Width > 1000)
            scale = 1000.0 / processed.Width;
        else if (processed.Height < 100)
            scale = 100.0 / processed.Height;

        if (scale != 1.0)
            Cv2.Resize(processed, processed, new Size(0, 0), scale, scale);

        return processed;
    }
}