using DataAccessLayer;
using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>
    /// Подготавливает начальные данные для базы данных приложения.
    /// </summary>
    public static class InitialData
    {
        /// <summary>
        /// Создаёт и заполняет базу данных начальными записями гонщиков.
        /// </summary>
        public static void Initialize()
        {
            var racers = new List<Racer>
            {
                new Racer { Name = "Mario", Kart = "Standard Kart", Speed = 70, WeightClass = "Medium" },
                new Racer { Name = "Bowser", Kart = "Badwagon", Speed = 90, WeightClass = "Heavy" },
                new Racer { Name = "Toad", Kart = "Biddybuggy", Speed = 60, WeightClass = "Light" }
            };
            Database.Initialize(racers);
        }
    }
}
