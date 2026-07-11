namespace Assignment_Advanced_01
{
    public static class Helper
    {
        public static void ResetArray<T>(T[] values) where T : struct
        {
            for(int i=0; i<values.Length; i++)
            {
                values[i] = default(T);
            }
        }
    }
}
