using MarioKart.Model;

namespace DataAccessLayer
{
    // SQL для конкретной сущности. Репозиторий не зависит от её полей.
    /// <summary>
    /// Хранит SQL-команды и имя таблицы для работы Dapper с конкретной сущностью.
    /// </summary>
    public class DapperMapping<T> where T : class, IDomainObject
    {
        public string Table { get; }
        public string InsertSql { get; }
        public string UpdateSql { get; }

        public DapperMapping(string table, string insertSql, string updateSql)
        {
            Table = table;
            InsertSql = insertSql;
            UpdateSql = updateSql;
        }
    }

    /// <summary>
    /// Задаёт SQL-команды для добавления и изменения записей гонщиков.
    /// </summary>
    public class RacerMapping : DapperMapping<Racer>
    {
        public RacerMapping() : base("Racers",
            "INSERT INTO Racers (Name, Kart, Speed, WeightClass) VALUES (@Name, @Kart, @Speed, @WeightClass)",
            "UPDATE Racers SET Name=@Name, Kart=@Kart, Speed=@Speed, WeightClass=@WeightClass WHERE Id=@Id")
        {
        }
    }
}
