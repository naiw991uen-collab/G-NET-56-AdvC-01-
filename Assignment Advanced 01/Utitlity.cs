namespace Assignment_Advanced_01
{
    public static class Utitlity
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T Temb = a;
            a = b;
            b = Temb;
        }


    }
}
