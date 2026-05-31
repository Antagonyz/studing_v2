using Microsoft.Extensions.Logging;

namespace studing.Services.Logging;

public static class FileLoggerExtensions
{
    public static ILoggingBuilder AddFile(
        this ILoggingBuilder builder,
        Action<FileLoggerOptions>? configure = null)
    {
        var options = new FileLoggerOptions();
        configure?.Invoke(options);

        builder.AddProvider(new FileLoggerProvider(options));
        return builder;
    }
}
