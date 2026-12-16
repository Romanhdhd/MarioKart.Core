using MarioKart.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализует операции чтения и изменения данных с помощью Entity Framework Core.
    /// </summary>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DatabaseSession session;
        private MarioKartContext context => session.Context ?? throw new InvalidOperationException("Нет активного Unit of Work");

        public EntityRepository(DatabaseSession session)
        {
            this.session = session;
        }

        /// <summary>
        /// Возвращает все записи из хранилища.
        /// </summary>
        public List<T> ReadAll()
        {
            return context.Set<T>().AsNoTracking().OrderBy(r => r.Id).ToList();
        }

        /// <summary>
        /// Находит запись по идентификатору.
        /// </summary>
        public T? ReadById(int id)
        {
            return context.Set<T>().AsNoTracking().FirstOrDefault(r => r.Id == id);
        }

        /// <summary>
        /// Добавляет сущность в хранилище.
        /// </summary>
        public void Add(T item)
        {
            context.Set<T>().Add(item);
        }

        /// <summary>
        /// Изменяет данные существующего гонщика.
        /// </summary>
        public void Update(T item)
        {
            T? old = context.Set<T>().Find(item.Id);
            if (old != null)
                context.Entry(old).CurrentValues.SetValues(item);
        }

        /// <summary>
        /// Удаляет гонщика с указанным идентификатором.
        /// </summary>
        public void Delete(int id)
        {
            T? item = context.Set<T>().Find(id);
            if (item != null)
                context.Set<T>().Remove(item);
        }
    }
}
