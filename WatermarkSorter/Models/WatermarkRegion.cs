namespace WatermarkSorter.Models;

public class WatermarkRegion
{
    public string Label { get; set; } = string.Empty;
    public double XPercent { get; set; }
    public double YPercent { get; set; }
    public double WidthPercent { get; set; }
    public double HeightPercent { get; set; }
}