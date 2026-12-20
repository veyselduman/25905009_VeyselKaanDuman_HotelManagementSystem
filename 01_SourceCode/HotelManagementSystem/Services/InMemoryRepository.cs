using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Services
{
    /// <summary>
    /// Bellek içi generic koleksiyon yöneticisi (List<T>).
    /// SRP: Sadece koleksiyon CRUD ve filtreleme sorumluluğunu taşır.
    /// DIP: Servisler bu somut sınıfa değil IRepository<T> arayüzüne bağımlıdır.
    /// </summary>
    public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> _items = new();
        private int _nextId = 1;

        public List<T> GetAll() => _items.ToList();

        public T GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public T Add(T entity)
        {
            if (entity == null)
                throw new BusinessRuleException("Eklenecek kayıt boş olamaz.");

            entity.Id = _nextId++;
            _items.Add(entity);
            return entity;
        }

        public void Update(T entity)
        {
            if (entity == null)
                throw new BusinessRuleException("Güncellenecek kayıt boş olamaz.");

            var index = _items.FindIndex(x => x.Id == entity.Id);
            if (index < 0)
                throw new BusinessRuleException($"Güncellenecek kayıt bulunamadı (ID: {entity.Id}).");

            _items[index] = entity;
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null)
                throw new BusinessRuleException($"Silinecek kayıt bulunamadı (ID: {id}).");

            _items.Remove(existing);
        }

        public List<T> Find(Func<T, bool> predicate) => _items.Where(predicate).ToList();
    }
}
