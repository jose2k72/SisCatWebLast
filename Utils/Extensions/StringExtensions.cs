namespace System;

public static class StringExtensions
{
    public static string[] Split(this string self, string separator, StringSplitOptions options = StringSplitOptions.None)
    {
        return self.Split(new string[] { separator }, options);
    }
}