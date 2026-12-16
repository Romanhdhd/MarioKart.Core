using Dapper;
using MarioKart.Model;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализует операции чтения и изменения данных с помощью Dapper.
    /// </summary>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DatabaseSession session;
        private readonly DapperMapping<T> mapping;
        private SqliteConnection connection => session.Connection ?? throw new InvalidOperationException("Нет активного Unit of Work");
        private SqliteTransaction transaction => session.Transaction ?? throw new InvalidOperationException("Нет активной транзакции");

        public DapperRepository(DatabaseSession session, DapperMapping<T> mapping)
        {
            this.session = session;
            this.mapping = mapping;
        }

        /// <summary>
        /// Возвращает все записи из хранилища.
        /// </summary>
        public List<T> ReadAll()
        {
            return connection.Query<T>($"SELECT * FROM {mapping.Table} ORDER BY Id", transaction: transaction).ToList();
        }

        /// <summary>
        /// Находит запись по идентификатору.
        /// </summary>
        public T? ReadById(int id)
        {
            return connection.QuerySingleOrDefault<T>($"SELECT * FROM {mapping.Table} WHERE Id = @id", new { id }, transaction);
        }

        /// <summary>
        /// Добавляет сущность в хранилище.
        /// </summary>
        public void Add(T item)
        {
            connection.Execute(mapping.InsertSql, item, transaction);
            item.Id = connection.ExecuteScalar<int>("SELECT last_insert_rowid()", transaction: transaction);
        }

        /// <summary>
        /// Изменяет данные существующего гонщика.
        /// </summary>
        public void Update(T item)
        {
            connection.Execute(mapping.UpdateSql, item, transaction);
        }

        /// <summary>
        /// Удаляет гонщика с указанным идентификатором.
        /// </summary>
        public void Delete(int id)
        {
            connection.Execute($"DELETE FROM {mapping.Table} WHERE Id = @id", new { id }, transaction);
        }
    }
}
