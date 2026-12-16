using DataAccessLayer;
using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>
    /// Реализует бизнес-правила и операции управления гонщиками.
    /// </summary>
    public class RacerService : IRacerService
    {
        private readonly IUnitOfWorkFactory factory;

        public RacerService(IUnitOfWorkFactory factory)
        {
            this.factory = factory;
        }

        /// <summary>
        /// Создаёт нового гонщика после проверки введённых данных.
        /// </summary>
        public Racer Create(string name, string kart, int speed, string weightClass)
        {
            CheckRacer(name, speed, weightClass);
            var racer = new Racer
            {
                Name = name.Trim(),
                Kart = kart.Trim(),
                Speed = speed,
                WeightClass = weightClass
            };
            using IUnitOfWork work = factory.Create();
            work.Racers.Add(racer);
            work.Save();
            return racer;
        }

        /// <summary>
        /// Возвращает список всех гонщиков.
        /// </summary>
        public List<Racer> GetAll()
        {
            using IUnitOfWork work = factory.Create();
            return work.Racers.ReadAll();
        }

        /// <summary>
        /// Возвращает гонщика с указанным идентификатором или null, если запись не найдена.
        /// </summary>
        public Racer? GetById(int id)
        {
            using IUnitOfWork work = factory.Create();
            return work.Racers.ReadById(id);
        }

        /// <summary>
        /// Изменяет данные существующего гонщика.
        /// </summary>
        public bool Update(int id, string newName, string newKart, int newSpeed, string newWeightClass)
        {
            using IUnitOfWork work = factory.Create();
            Racer? racer = work.Racers.ReadById(id);
            if (racer == null) return false;

            CheckRacer(newName, newSpeed, newWeightClass);
            racer.Name = newName.Trim();
            racer.Kart = newKart.Trim();
            racer.Speed = newSpeed;
            racer.WeightClass = newWeightClass;
            work.Racers.Update(racer);
            work.Save();
            return true;
        }

        /// <summary>
        /// Удаляет гонщика с указанным идентификатором.
        /// </summary>
        public bool Delete(int id)
        {
            using IUnitOfWork work = factory.Create();
            if (work.Racers.ReadById(id) == null) return false;
            work.Racers.Delete(id);
            work.Save();
            return true;
        }

        private void CheckRacer(string name, int speed, string weightClass)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Введите имя гонщика!");
            if (speed < 1 || speed > 200)
                throw new ArgumentException("Скорость должна быть от 1 до 200.");
            if (weightClass != "Light" && weightClass != "Medium" && weightClass != "Heavy")
                throw new ArgumentException("Выберите Light, Medium или Heavy.");
        }
    }
}
