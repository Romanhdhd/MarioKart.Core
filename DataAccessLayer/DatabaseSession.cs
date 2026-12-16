using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    // Текущая сессия для репозиториев, зарегистрированных как Singleton.
    /// <summary>
    /// Хранит текущие объекты подключения и контекста базы данных для рабочей единицы.
    /// </summary>
    public class DatabaseSession
    {
        public MarioKartContext? Context { get; set; }
        public SqliteConnection? Connection { get; set; }
        public SqliteTransaction? Transaction { get; set; }
    }
}
