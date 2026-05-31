namespace studing.Model;

public class SchemeDefinition
{
    public string Title { get; set; } = string.Empty;
    public string BackgroundImage { get; set; } = string.Empty;

    // Размер исходной картинки, по которой расставляются точки
    public float SourceWidth { get; set; }
    public float SourceHeight { get; set; }

    public List<ConnectionPoint> Points { get; set; } = new();
    public List<WireConnection> CorrectConnections { get; set; } = new();
}