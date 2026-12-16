using MarioKart.Model;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// Объединяет операции Dapper в одну рабочую единицу с транзакцией.
    /// </summary>
    public class DapperUnitOfWork : IUnitOfWork
    {
        private readonly DatabaseSession session;
        private readonly SqliteConnection connection;
        private readonly SqliteTransaction transaction;
        public IRepository<Racer> Racers { get; }

        public DapperUnitOfWork(DatabaseSession session, IRepository<Racer> racers)
        {
            if (session.Context != null || session.Connection != null)
                throw new InvalidOperationException("Unit of Work уже открыт");

            this.session = session;
            connection = new SqliteConnection(Database.ConnectionString);
            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();
            }
            catch
            {
                connection.Dispose();
                throw;
            }

            session.Connection = connection;
            session.Transaction = transaction;
            Racers = racers;
        }

        /// <summary>
        /// Сохраняет изменения в базе данных.
        /// </summary>
        public void Save()
        {
            transaction.Commit();
        }

        /// <summary>
        /// Освобождает ресурсы рабочей единицы и связанные с ней объекты.
        /// </summary>
        public void Dispose()
        {
            session.Transaction = null;
            session.Connection = null;
            try
            {
                transaction.Dispose();
            }
            finally
            {
                connection.Dispose();
            }
        }
    }
}
