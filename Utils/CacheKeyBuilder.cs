using System.Text;

public static class CacheKeyBuilder
{
    public static string BuildCacheKey(string name, object parameters)
    {
        var properties = parameters.GetType().GetProperties();
        var keyBuilder = new StringBuilder(name);

        foreach (var property in properties)
        {
            var value = property.GetValue(parameters);
            keyBuilder.Append($"_{property.Name}:{value}");
        }

        return keyBuilder.ToString();
    }
}
