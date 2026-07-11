namespace Assignment_Advanced_01
{
    public class Cache<TKey , TValue>
    {
        private readonly Dictionary<TKey, CacheItem<TValue>> _items = new Dictionary<TKey, CacheItem<TValue>>();
        private readonly TimeSpan _defaultExpiration;

        // Constructor: set a default expiration duration (e.g., 5 minutes)
        public Cache(TimeSpan? defaultExpiration = null)
        {
            _defaultExpiration = defaultExpiration ?? TimeSpan.FromMinutes(5);
        }

        // Add or update an item, with optional custom expiration
        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            var expirationTime = DateTime.Now.Add(expiration ?? _defaultExpiration);

            _items[key] = new CacheItem<TValue>
            {
                Value = value,
                ExpirationTime = expirationTime
            };
        }

        // Get a value; returns default(TValue) if not found or expired
        public TValue Get(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem<TValue> item))
            {
                if (item.IsExpired)
                {
                    _items.Remove(key);   
                    return default(TValue);
                }
                return item.Value;
            }
            return default(TValue);
        }

        public bool TryGet(TKey key, out TValue value)
        {
            if (_items.TryGetValue(key, out CacheItem<TValue> item))
            {
                if (item.IsExpired)
                {
                    _items.Remove(key);
                    value = default(TValue);
                    return false;
                }
                value = item.Value;
                return true;
            }
            value = default(TValue);
            return false;
        }
        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (_items.TryGetValue(key, out CacheItem<TValue> item))
            {
                if (item.IsExpired)
                {
                    _items.Remove(key);
                    return false;
                }
                return true;
            }
            return false;
        }

    }
}
