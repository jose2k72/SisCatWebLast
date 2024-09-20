using System.Text;

namespace System;

public static class ExceptionExtensions
{
    public static string InToString(this Exception self, bool deepSearch = true, bool includeStackTrace = false,
        string separator = ">", string incSeparator = "=")
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine($"Message: {self.Message}");
        if (includeStackTrace)
        {
            builder.AppendLine($"Stack Trace: {self.StackTrace}");
        }

        if (deepSearch && self.InnerException != null)
        {
            builder.AppendLine(incSeparator + separator);
            builder.AppendLine(self.InnerException.InToString(includeStackTrace: includeStackTrace, separator: incSeparator + separator, incSeparator: incSeparator));
        }

        return builder.ToString();
    }
}