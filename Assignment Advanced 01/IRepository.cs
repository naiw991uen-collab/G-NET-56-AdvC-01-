namespace Assignment_Advanced_01
{
    public interface IRepository<T>  where T : class
    {
        void  Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        List<T> GetAll();
        T GetById(int id);
    }
}
