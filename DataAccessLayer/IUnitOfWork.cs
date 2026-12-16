using MarioKart.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Определяет контракт рабочей единицы для согласованного выполнения операций с данными.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Racer> Racers { get; }
        void Save();
    }
}
