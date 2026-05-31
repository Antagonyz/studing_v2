namespace studing.Model;

public class ConnectionPoint
{
    public string Id { get; set; } = string.Empty;

    // Координаты точки В КООРДИНАТАХ ИСХОДНОЙ КАРТИНКИ
    public float X { get; set; }
    public float Y { get; set; }

    public float Radius { get; set; } = 18f;

    public bool IsVisible { get; set; } = true;
}