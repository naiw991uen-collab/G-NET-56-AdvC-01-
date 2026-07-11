namespace Assignment_Advanced_01
{
    public class AnimalShelter<T> where T : Animal
    {
        private List<T> animals = new List<T>();
        public void AddAnimal(T animal)
        {
            animals.Add(animal);
        }

        public void ShowAnimalSound()
        {
            foreach (T animal in animals) 
            {
                animal.MakeSound();
            }
        }

    }
}
