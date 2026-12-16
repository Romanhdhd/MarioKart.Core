using MarioKart.Model;
using Microsoft.Data.Sqlite;

namespace DataAccessLayer
{
    /// <summary>
    /// Отвечает за создание и первоначальную настройку файла базы данных.
    /// </summary>
    public static class Database
    {
        public static string FilePath { get; } = Path.Combine(FindFolder(), "MarioKart.db");

        private static string FindFolder()
        {
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "MarioKart.Core.slnx")))
                    return directory.FullName;
                directory = directory.Parent;
            }

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MarioKart");
        }

        public static string ConnectionString => new SqliteConnectionStringBuilder
        {
            DataSource = FilePath
        }.ToString();

        /// <summary>
        /// Создаёт и заполняет базу данных начальными записями гонщиков.
        /// </summary>
        public static void Initialize(List<Racer> racers)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            using var context = new MarioKartContext();
            // Начальные данные нужны только при создании базы.
            if (!context.Database.EnsureCreated()) return;
            context.Racers.AddRange(racers);
            context.SaveChanges();
        }
    }
}
