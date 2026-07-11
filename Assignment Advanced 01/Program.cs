using System.Data;
using System.Reflection;

namespace Assignment_Advanced_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01 

            // A generic class uses type parameters that are replaced with actual types when you create an instance.The type parameter `T` acts as a placeholder.
            // use generics because Compile-time type checking, No boxing/unboxing for value types, One implementation for all types and Better IDE support and discovery


            #endregion

            #region Question 2

            //Container<string> container = new Container<string>();
            //container.Add("Hello");
            //container.Add("World");
            //Console.WriteLine(container.Get(0));
            //Console.WriteLine(container.Get(1));

            //Container<int> container1 = new Container<int>();
            //container1.Add(10);
            //container1.Add(20);
            //Console.WriteLine(container1.Get(0));
            //Console.WriteLine(container1.Get(1));

            #endregion

            #region Question 3

            // Generic classes can have multiple type parameters. Common examples: Dictionary<TKey, TValue>, Tuple<T1, T2>

            //Pair<string, int> pair = new Pair<string, int>("Nasr", 23);
            //Console.WriteLine(pair);


            #endregion

            #region Question 4

            //  A generic method declares its own type parameter(s). It can exist in both generic and non-generic classes. The compiler often infers the type argument.

            //int X = 10;
            //int Y = 20;
            //Utitlity.Swap<int>(ref X, ref Y);
            //Console.WriteLine($"X = {X} , Y = {Y}");


            #endregion

            #region Question 5

            //int[]  ints = { 1, 2, 3, 7,65,43,10};
            //int max =FindMaximum.FindMax(ints);
            //Console.WriteLine(max);


            #endregion

            #region Question 6

            //Generic interfaces define contracts with type parameters.Classes implementing them specify the actual types.





            #endregion

            #region Question 7

            //where T : struct restricts T to value types only. Useful when you need value semantics (copy, no null).

            //int[]  ints = { 1, 2, 3 };
            //Console.WriteLine("Before Reset: " + string.Join(", ", ints));
            //Helper.ResetArray(ints);
            //Console.WriteLine("After Reset: " + string.Join(", ", ints));

            #endregion

            #region Questoin 8

            // where T : class restricts T to reference types only. This allows T to be null and enables reference comparison.

            //ContainerClass<Person> container = new ContainerClass<Person>();
            //container.SetItem(new Person { Name = "Nasr"});
            //container.ShowItem();


            #endregion

            #region Question 9

            //where T : new () requires T to have a public parameterless constructor.This allows you to create instances of T inside the generic code.

            //Car car = Factory<Car>.CreateInstance();
            //car.Model = "BMW";
            //Console.WriteLine($"Model:  {car.Model}");

            #endregion

            #region Question 10

            // where T : IInterface requires T to implement a specific interface. This enables calling interface methods on type parameter.

            //int[] numbers = { 1, 2, 3, 7, 5 };
            //Console.WriteLine("Before Sort: " + string.Join(", ", numbers));

            //Sorter<int> sorter = new Sorter<int>();
            //sorter.BubbleSort(numbers);
            //Console.WriteLine("After Sort:  " + string.Join(", ", numbers));


            #endregion

            #region Question 11

            // The base class constraint in generic programming (e.g., C#) restricts a generic type parameter so that the type argument must be, or derive from, a specific base class. This ensures that whatever type is used for T,
            // it will have access to the members (properties, methods, fields) defined in that base class.

            //AnimalShelter<Dog> animalShelter = new AnimalShelter<Dog>();
            //animalShelter.AddAnimal(new Dog { Name = "Alex" });
            //animalShelter.ShowAnimalSound();



            #endregion

            #region Question 12

            // You can combine multiple constraints for a single type parameter, and have different constraints for different type parameters.

            //EntityManager<Product> entityManager = new EntityManager<Product>();

            //Product product = entityManager.CreateAndSave();

            //Console.WriteLine($"Product Name: {product.Name}");
            //Console.WriteLine($"Product Price: {product.Price}");
            #endregion

            #region Question 13

            // default(T) or default returns the default value for type T: null for reference types, 0/false for value types.



            #endregion

            #region Question 15

            //SafeList<int> safeList = new SafeList<int>();
            //safeList.Add(10);
            //safeList.Add(20);
            //safeList.Add(30);

            //Console.WriteLine(safeList[1]);
            //Console.WriteLine(safeList[10]);
            //Console.WriteLine(safeList[2]);

            #endregion

            #region Question 15

            // Covariance allows you to use a more derived type than originally specified. Marked with out keyword. T can only appear in output positions.

            #endregion

            #region Question 16

            //  Contravariance allows you to use a less derived type than originally specified. Marked with in keyword. T can only appear in input positions.

            #endregion

            #region Question 17

            // Covariance (out):  Direction	is Derived to Base, Output only (return), IEnumerable<out T>, and Producer of T

            // Contravariance (in): Direction is Base to Derived, Input only (parameter), Action<in T>, and Consumer of T


            #endregion

            #region Question 18

            // Each closed generic type has its own copy of static fields. List<int> and List<string> have separate static data!

            #endregion

            #region Question 19

            // Generic classes can inherit from other generic or non-generic classes.
            // Several patterns are possible:

            // 1.Closed constructed base class - specifying a concrete type:
            // public class CarRepository : Repository<Car> { }

            // 2. Open generic derived class - passing the type parameter along:
            // public class LoggingRepository<T> : Repository<T> { }

            // 3. Constrained derived class - adding extra constraints:
            // public class AnimalRepository<T> : Repository<T> where T : Animal { }

            #endregion

            #region Question 20

            //Cache<string, string> cache = new Cache<string, string>(TimeSpan.FromSeconds(3));

            //cache.Add("user1", "Alice");
            //cache.Add("user2", "Bob", TimeSpan.FromSeconds(10));   

            //Console.WriteLine(cache.Get("user1"));       
            //Console.WriteLine(cache.Contains("user1"));  

            //Console.WriteLine("Waiting 4 seconds...");
            //Thread.Sleep(4000);

            //Console.WriteLine(cache.Contains("user1"));  
            //Console.WriteLine(cache.Get("user1") ?? "Not Found");   

            #endregion
        }
    }
}
