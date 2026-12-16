using MarioKart.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Представляет контекст Entity Framework Core для базы данных Mario Kart.
    /// </summary>
    public class MarioKartContext : DbContext
    {
        public DbSet<Racer> Racers => Set<Racer>();

        /// <summary>
        /// Настраивает подключение Entity Framework Core к базе данных.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(DataAccessLayer.Database.ConnectionString);
        }

        /// <summary>
        /// Настраивает отображение сущностей на структуру базы данных.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Racer>().ToTable("Racers").HasKey(r => r.Id);
        }
    }
}
