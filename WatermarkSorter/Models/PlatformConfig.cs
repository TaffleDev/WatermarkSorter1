using System.Collections.Generic;
using WatermarkSorter.Models;

namespace WatermarkSorter.Models;

public class PlatformConfig
{
    public string Name { get; set; } = string.Empty;
    public string OcrLanguage { get; set; } = "eng";
    public List<WatermarkRegion> Regions { get; set; } = new();

    public static List<PlatformConfig> AllPlatforms => new()
    {
        new PlatformConfig
        {
            Name = "TikTok",
            OcrLanguage = "eng+jpn",
            Regions = new List<WatermarkRegion>
            {
                // Percentage based — works on any video resolution
                new() { Label = "Top-Left",     XPercent = 0.0,  YPercent = 0.0,  WidthPercent = 0.25, HeightPercent = 0.10 },
                new() { Label = "Top-Right",    XPercent = 0.75, YPercent = 0.0,  WidthPercent = 0.25, HeightPercent = 0.10 },
                new() { Label = "Bottom-Left",  XPercent = 0.0,  YPercent = 0.90, WidthPercent = 0.25, HeightPercent = 0.10 },
                new() { Label = "Bottom-Right", XPercent = 0.75, YPercent = 0.90, WidthPercent = 0.25, HeightPercent = 0.10 },
            }
        },

        // Add YouTube here when needed:
        // new PlatformConfig
        // {
        //     Name = "YouTube",
        //     OcrLanguage = "eng",
        //     Regions = new List<WatermarkRegion>
        //     {
        //         new() { Label = "Bottom-Right", XPercent = 0.85, YPercent = 0.90, WidthPercent = 0.15, HeightPercent = 0.10 },
        //     }
        // },
    };
}