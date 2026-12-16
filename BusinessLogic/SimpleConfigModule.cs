using DataAccessLayer;
using MarioKart.Model;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogic
{
    /// <summary>
    /// Настраивает внедрение зависимостей и создаёт контейнер приложения.
    /// </summary>
    public static class SimpleConfigModule
    {
        /// <summary>
        /// Регистрирует зависимости приложения и возвращает настроенный контейнер.
        /// </summary>
        public static ServiceProvider CreateContainer(bool useDapper = false)
        {
            InitialData.Initialize();

            var services = new ServiceCollection();
            services.AddSingleton<DatabaseSession>();

            if (useDapper)
            {
                services.AddSingleton<DapperMapping<Racer>, RacerMapping>();
                services.AddSingleton<IRepository<Racer>, DapperRepository<Racer>>();
                services.AddSingleton<IUnitOfWorkFactory, DapperUnitOfWorkFactory>();
            }
            else
            {
                services.AddSingleton<IRepository<Racer>, EntityRepository<Racer>>();
                services.AddSingleton<IUnitOfWorkFactory, EntityUnitOfWorkFactory>();
            }

            services.AddSingleton<IRacerService, RacerService>();
            services.AddSingleton<IRacerStatistics, RacerStatistics>();
            services.AddSingleton<ILogic, Logic>();
            return services.BuildServiceProvider();
        }
    }
}
