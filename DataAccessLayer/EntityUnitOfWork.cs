using MarioKart.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Объединяет операции Entity Framework Core в одну рабочую единицу.
    /// </summary>
    public class EntityUnitOfWork : IUnitOfWork
    {
        private readonly DatabaseSession session;
        private readonly MarioKartContext context;
        public IRepository<Racer> Racers { get; }

        public EntityUnitOfWork(DatabaseSession session, IRepository<Racer> racers)
        {
            if (session.Context != null || session.Connection != null)
                throw new InvalidOperationException("Unit of Work уже открыт");

            this.session = session;
            context = new MarioKartContext();
            session.Context = context;
            Racers = racers;
        }

        /// <summary>
        /// Сохраняет изменения в базе данных.
        /// </summary>
        public void Save()
        {
            context.SaveChanges();
        }

        /// <summary>
        /// Освобождает ресурсы рабочей единицы и связанные с ней объекты.
        /// </summary>
        public void Dispose()
        {
            session.Context = null;
            context.Dispose();
        }
    }
}
