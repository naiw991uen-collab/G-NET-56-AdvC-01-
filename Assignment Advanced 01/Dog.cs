namespace Assignment_Advanced_01
{
    public class Dog :Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks");
        }
    }
}
