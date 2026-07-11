namespace Assignment_Advanced_01
{
    public static class Factory<T> where T : new()
    {
        public static T CreateInstance() 
        {
            return new T(); 
        }
    }
}
