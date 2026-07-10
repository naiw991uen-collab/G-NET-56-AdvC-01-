namespace Assignment_Advanced_01
{
    public  static class FindMaximum
    {
        public static T FindMax<T>(T[] values) where T :  IComparable<T>
        {
            if (values == null || values.Length == 0)
                throw new ArgumentNullException(nameof(values), "The list must contain at least one item.");
            T max = values[0];
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i].CompareTo(max) >0)
                    max = values[i];        
            }
            return max;
        }
    }
}
