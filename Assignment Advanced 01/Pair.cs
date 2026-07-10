namespace Assignment_Advanced_01
{
    public class Pair<TKey , TValue>
    {
        public TKey First { get; set; }
        public TValue Secound { get; set; }
        public Pair(TKey first, TValue secound)
        {
            First = first;
            Secound = secound;
        }

        public override string ToString()
        {
            return $"{First}, {Secound}";
        }

    }
}
