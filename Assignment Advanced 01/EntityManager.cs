using System.Security.Principal;

namespace Assignment_Advanced_01
{
    public class EntityManager<T> where T : class,new()
    {
        public T CreateAndSave()
        {
            var entity = new T(); 
            return entity;
        }
    }
}
