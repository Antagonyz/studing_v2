using System.Text;
using Microsoft.Extensions.Logging;

namespace studing.Services.Logging;

public sealed class FileLogger : ILogger
{
    private readonly string _categoryName;
    private readonly FileLoggerOptions _options;
    private readonly object _syncRoot;
    private readonly Func<bool> _isDisposed;

    public FileLogger(
        string categoryName,
        FileLoggerOptions options,
        object syncRoot,
        Func<bool> isDisposed)
    {
        _categoryName = categoryName;
        _options = options;
        _syncRoot = syncRoot;
        _isDisposed = isDisposed;
    }

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull
    {
        return NullScope.Instance;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel != LogLevel.None && logLevel >= _options.MinimumLevel;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (_isDisposed() || !IsEnabled(logLevel))
            return;

        string message = formatter(state, exception);
        if (string.IsNullOrWhiteSpace(message) && exception == null)
            return;

        string filePath = Path.Combine(
            _options.DirectoryPath,
            $"{_options.FileNamePrefix}-{DateTimeOffset.Now:yyyy-MM-dd}.log");

        var builder = new StringBuilder();
        builder.Append(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz"));
        builder.Append(" [").Append(logLevel).Append("] ");
        builder.Append(_categoryName);

        if (eventId.Id != 0 || !string.IsNullOrWhiteSpace(eventId.Name))
            builder.Append(" EventId=").Append(eventId.Id).Append(':').Append(eventId.Name);

        builder.Append(" | ").AppendLine(message);

        if (exception != null)
            builder.AppendLine(exception.ToString());

        lock (_syncRoot)
        {
            Directory.CreateDirectory(_options.DirectoryPath);
            File.AppendAllText(filePath, builder.ToString(), Encoding.UTF8);
        }
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose()
        {
        }
    }
}
