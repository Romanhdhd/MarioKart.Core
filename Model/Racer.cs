namespace MarioKart.Model
{
    /// <summary>
    /// Описывает гонщика и его характеристики в приложении Mario Kart.
    /// </summary>
    public class Racer : IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;        // Mario, Bowser, Peach и т.д.
        public string Kart { get; set; } = string.Empty;        // Standard Kart, Badwagon
        public int Speed { get; set; }          // Скорость
        public string WeightClass { get; set; } = string.Empty; // Light, Medium, Heavy

        /// <summary>
        /// Возвращает текстовое представление гонщика.
        /// </summary>
        public override string ToString()
        {
            return $"[{Id}] {Name} | Карт: {Kart} | Скорость: {Speed} | Вес: {WeightClass}";
        }
    }
}
