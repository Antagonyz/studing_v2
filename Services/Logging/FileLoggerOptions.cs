using Microsoft.Extensions.Logging;

namespace studing.Services.Logging;

public sealed class FileLoggerOptions
{
    public string DirectoryPath { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "studing",
        "logs");

    public string FileNamePrefix { get; set; } = "app";

    public LogLevel MinimumLevel { get; set; } = LogLevel.Information;
}
