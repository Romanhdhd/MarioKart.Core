using MarioKart.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Создаёт экземпляры рабочей единицы для доступа к данным через Entity Framework Core.
    /// </summary>
    public class EntityUnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly DatabaseSession session;
        private readonly IRepository<Racer> racers;

        public EntityUnitOfWorkFactory(DatabaseSession session, IRepository<Racer> racers)
        {
            this.session = session;
            this.racers = racers;
        }

        /// <summary>
        /// Создаёт нового гонщика после проверки введённых данных.
        /// </summary>
        public IUnitOfWork Create()
        {
            return new EntityUnitOfWork(session, racers);
        }
    }
}
