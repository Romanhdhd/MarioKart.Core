using DataAccessLayer;
using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>
    /// Вычисляет статистические показатели на основе сохранённых данных о гонщиках.
    /// </summary>
    public class RacerStatistics : IRacerStatistics
    {
        private readonly IUnitOfWorkFactory factory;

        public RacerStatistics(IUnitOfWorkFactory factory)
        {
            this.factory = factory;
        }

        // Самый быстрый гонщик
        /// <summary>
        /// Возвращает гонщика с наибольшим показателем скорости.
        /// </summary>
        public Racer? GetFastestRacer()
        {
            using IUnitOfWork work = factory.Create();
            return work.Racers.ReadAll().OrderByDescending(r => r.Speed).FirstOrDefault();
        }

        // Группировка по весу
        public Dictionary<string, List<Racer>> GroupByWeightClass()
        {
            using IUnitOfWork work = factory.Create();
            return work.Racers.ReadAll()
                .GroupBy(r => r.WeightClass)
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }
}
