using System.Collections.Concurrent;

namespace AdvancedOtusHome
{
    public class CacheStore
    {
        private long _setCount;
        private long _getCount;
        private long _deleteCount;

        private readonly ConcurrentDictionary<string, string> _store = new();

        /// <summary>Добавляет значение по ключу или перезаписывает существующее.</summary>
        public void Set(string key, string value)
        {
            _store[key] = value;
            Interlocked.Increment(ref _setCount);
        }

        /// <summary>Возвращает значение по ключу или <c>null</c>, если ключа нет.</summary>
        public string? Get(string key)
        {
           
            var value = _store.GetValueOrDefault(key);
            Interlocked.Increment(ref _getCount);
            return value;
        }

        /// <summary>Удаляет ключ и значение.</summary>
        public void Delete(string key)
        {
            _store.TryRemove(key, out _);
            Interlocked.Increment(ref _deleteCount);
        }

        public (long setCount, long getCount, long deleteCount) GetStatistics()
        {
            return (Interlocked.Read(ref _setCount),
                Interlocked.Read(ref _getCount),
                Interlocked.Read(ref _deleteCount));
        }
    }
}
