namespace Assignment_Advanced_01
{
    public class ContainerClass<T> where T : class
    {
        private T _value;
        public void SetItem(T  item)
        {
            this._value = item;
        }

        public void ShowItem()
        {
            if (_value == null)
                Console.WriteLine("No item set");
            Console.WriteLine("Item: " + _value);
        }
    }
}
