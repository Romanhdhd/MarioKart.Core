namespace Shared;

/// <summary>Объединяет контракты событий и отображения для пользовательского интерфейса MarioKart.</summary>
public interface IView : IRacerView
{
}

/// <summary>Определяет события пользовательских действий и методы отображения данных о гонщиках.</summary>
public interface IRacerView
{
    event Action? RacersRequested;
    event Action<RacerDto>? AddRacerRequested;
    event Action<RacerDto>? UpdateRacerRequested;
    event Action<int>? DeleteRacerRequested;
    event Action? FastestRacerRequested;
    event Action? GroupByWeightRequested;

    void ShowRacers(List<RacerDto> racers);
    void ShowFastestRacer(RacerDto? racer);
    void ShowWeightGroups(Dictionary<string, List<RacerDto>> groups);
    void ShowMessage(string message, string title = "Информация");
}
