using MarioKart.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Создаёт экземпляры рабочей единицы для доступа к данным через Dapper.
    /// </summary>
    public class DapperUnitOfWorkFactory : IUnitOfWorkFactory
    {
        private readonly DatabaseSession session;
        private readonly IRepository<Racer> racers;

        public DapperUnitOfWorkFactory(DatabaseSession session, IRepository<Racer> racers)
        {
            this.session = session;
            this.racers = racers;
        }

        /// <summary>
        /// Создаёт нового гонщика после проверки введённых данных.
        /// </summary>
        public IUnitOfWork Create()
        {
            return new DapperUnitOfWork(session, racers);
        }
    }
}
