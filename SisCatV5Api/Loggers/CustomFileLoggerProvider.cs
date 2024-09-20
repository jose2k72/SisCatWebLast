using Utils;

namespace SisCatV5Api.Loggers;

// Customized ILoggerProvider, writes logs to text files
public class CustomFileLoggerProvider : ILoggerProvider
{
    private readonly StreamWriter _logFileWriter;

    public CustomFileLoggerProvider(string logFilePath)
    {
        var logDirPath = Path.GetDirectoryName(logFilePath);
        DirectoryUtils.GrantDirectoryExistence(logDirPath);

        _logFileWriter = new StreamWriter(logFilePath, append: true);
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new CustomFileLogger(categoryName, _logFileWriter);
    }

    public void Dispose()
    {
        _logFileWriter.Dispose();
    }
}