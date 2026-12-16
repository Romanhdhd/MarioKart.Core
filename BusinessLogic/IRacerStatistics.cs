using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>Бизнес-функции для списка гонщиков.</summary>
    public interface IRacerStatistics
    {
        Racer? GetFastestRacer();
        Dictionary<string, List<Racer>> GroupByWeightClass();
    }
}
