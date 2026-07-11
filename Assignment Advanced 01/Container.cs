namespace Assignment_Advanced_01
{
    public class Container<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item) 
        {
            _items.Add(item);
        }

        public T Get(int index) 
        {
            if(index < 0 ||  index >= _items.Count)
                throw new ArgumentOutOfRangeException("Index is outof range");
            return _items[index];
        }
    }
}
