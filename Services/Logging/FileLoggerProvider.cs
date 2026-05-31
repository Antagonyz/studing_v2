using Microsoft.Extensions.Logging;

namespace studing.Services.Logging;

public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly FileLoggerOptions _options;
    private readonly object _syncRoot = new();
    private bool _disposed;

    public FileLoggerProvider(FileLoggerOptions options)
    {
        _options = options;
        Directory.CreateDirectory(_options.DirectoryPath);
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new FileLogger(categoryName, _options, _syncRoot, () => _disposed);
    }

    public void Dispose()
    {
        _disposed = true;
    }
}
