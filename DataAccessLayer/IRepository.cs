using MarioKart.Model;

namespace DataAccessLayer
{
    /// <summary>Чтение сущностей из базы.</summary>
    public interface IReadRepository<T> where T : class, IDomainObject
    {
        List<T> ReadAll();
        T? ReadById(int id);
    }

    /// <summary>Изменение данных в базе.</summary>
    public interface IWriteRepository<T> where T : class, IDomainObject
    {
        void Add(T item);
        void Delete(int id);
        void Update(T item);
    }

    /// <summary>
    /// Объединяет контракты чтения и изменения сущностей.
    /// </summary>
    public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : class, IDomainObject
    {
    }
}
