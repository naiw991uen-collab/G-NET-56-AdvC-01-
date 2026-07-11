namespace Assignment_Advanced_01
{
    public class CacheItem<TValue>
    {
        public TValue Value { get; set; }
        public DateTime ExpirationTime { get; set; }
        public bool IsExpired => DateTime.Now >= ExpirationTime;
    }
}
