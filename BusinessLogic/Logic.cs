using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>
    /// Объединяет сервисы работы с гонщиками и статистики в единый интерфейс для представлений.
    /// </summary>
    public class Logic : ILogic
    {
        private readonly IRacerService racers;
        private readonly IRacerStatistics statistics;

        public Logic(IRacerService racers, IRacerStatistics statistics)
        {
            this.racers = racers;
            this.statistics = statistics;
        }

        /// <summary>
        /// Создаёт нового гонщика после проверки введённых данных.
        /// </summary>
        public Racer Create(string name, string kart, int speed, string weightClass)
        {
            return racers.Create(name, kart, speed, weightClass);
        }

        /// <summary>
        /// Возвращает список всех гонщиков.
        /// </summary>
        public List<Racer> GetAll()
        {
            return racers.GetAll();
        }

        /// <summary>
        /// Возвращает гонщика с указанным идентификатором или null, если запись не найдена.
        /// </summary>
        public Racer? GetById(int id)
        {
            return racers.GetById(id);
        }

        /// <summary>
        /// Изменяет данные существующего гонщика.
        /// </summary>
        public bool Update(int id, string newName, string newKart, int newSpeed, string newWeightClass)
        {
            return racers.Update(id, newName, newKart, newSpeed, newWeightClass);
        }

        /// <summary>
        /// Удаляет гонщика с указанным идентификатором.
        /// </summary>
        public bool Delete(int id)
        {
            return racers.Delete(id);
        }

        /// <summary>
        /// Возвращает гонщика с наибольшим показателем скорости.
        /// </summary>
        public Racer? GetFastestRacer()
        {
            return statistics.GetFastestRacer();
        }

        public Dictionary<string, List<Racer>> GroupByWeightClass()
        {
            return statistics.GroupByWeightClass();
        }
    }
}
