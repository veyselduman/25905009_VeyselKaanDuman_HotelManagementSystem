namespace HotelManagementSystem.Interfaces
{
    /// <summary>
    /// Generic bellek içi veri erişim sözleşmesi (DIP ve Generics).
    /// </summary>
    public interface IRepository<T> where T : class, IEntity
    {
        List<T> GetAll();
        T GetById(int id);
        T Add(T entity);
        void Update(T entity);
        void Delete(int id);
        List<T> Find(Func<T, bool> predicate);
    }
}
