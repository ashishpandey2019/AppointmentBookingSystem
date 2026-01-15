using Microsoft.Extensions.Caching.Memory;

namespace AppointmentBookingSystem.Services
{
    public interface ICacheService
    {
        T? Get<T>(string key);
        Task<T?> GetAsync<T>(string key);
        void Set<T>(string key, T value, TimeSpan? expiration = null);
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null);
        void Remove(string key);
        Task RemoveAsync(string key);
        void RemoveByPattern(string pattern);
    }

    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private static readonly HashSet<string> CacheKeys = new();
        private static readonly object LockObject = new object();

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public T? Get<T>(string key)
        {
            return _cache.TryGetValue(key, out T? value) ? value : default;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            return await Task.FromResult(Get<T>(key));
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var cacheEntryOptions = new MemoryCacheEntryOptions();

            if (expiration.HasValue)
            {
                cacheEntryOptions.AbsoluteExpirationRelativeToNow = expiration;
            }
            else
            {
                cacheEntryOptions.SlidingExpiration = TimeSpan.FromMinutes(30);
            }

            _cache.Set(key, value, cacheEntryOptions);

            lock (LockObject)
            {
                CacheKeys.Add(key);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            await Task.Run(() => Set(key, value, expiration));
        }

        public void Remove(string key)
        {
            _cache.Remove(key);

            lock (LockObject)
            {
                CacheKeys.Remove(key);
            }
        }

        public async Task RemoveAsync(string key)
        {
            await Task.Run(() => Remove(key));
        }

        public void RemoveByPattern(string pattern)
        {
            lock (LockObject)
            {
                var keysToRemove = CacheKeys.Where(k => k.Contains(pattern)).ToList();

                foreach (var key in keysToRemove)
                {
                    _cache.Remove(key);
                    CacheKeys.Remove(key);
                }
            }
        }
    }
}
