using System.Runtime.Caching;
using Contracts;

namespace Cache
{
    public class CacheService : ICacheService
    {
        private MemoryCache _cache = MemoryCache.Default;

        public object Get(string key)
        {
            return _cache.Get(key);
        }

        public void Add(string key, object value)
        {
            _cache.Set(key, value, DateTimeOffset.Now.AddMinutes(5));
        }

        public void Remove(string key)
        {
            _cache.Remove(key);
        }
    }

}
