using SkiaSharp;

namespace studing.Model;

public class WireConnection
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;

    // Необязательные промежуточные точки маршрута
    public List<SKPoint> RoutePoints { get; set; } = new();
}