using SisCatV5Api.Loggers;

namespace SisCatV5Api.Extensions;

public static class LoggerExtensions
{
    public static ILoggingBuilder AddCustomFileLogger(this ILoggingBuilder builder, string logFilePath)
    {
        //using (StreamWriter logFileWriter = new StreamWriter(logFilePath, append: true))
        //{
        //    builder.AddSimpleConsole(options =>
        //    {
        //        options.IncludeScopes = true;
        //        options.SingleLine = true;
        //        options.TimestampFormat = "HH:mm:ss ";
        //    });

        //    //Add a custom log provider to write logs to text files
        //    builder.AddProvider(new CustomFileLoggerProvider(logFileWriter));
        //}

        builder.AddSimpleConsole(options =>
        {
            options.IncludeScopes = true;
            options.SingleLine = true;
            options.TimestampFormat = "HH:mm:ss ";
        });

        //Add a custom log provider to write logs to text files
        builder.AddProvider(new CustomFileLoggerProvider(logFilePath));

        return builder;
    }
}