using BusinessLogic;
using Shared;

namespace Presenter;

/// <summary>Обрабатывает запросы представления гонщиков и связывает View с бизнес-логикой.</summary>
public sealed class RacerPresenter : IDisposable
{
    private readonly IView view;
    private readonly ILogic logic;

    /// <summary>Создаёт презентер и подписывается на события пользовательского представления.</summary>
    /// <param name="view">Пользовательское представление.</param>
    /// <param name="logic">Фасад бизнес-логики.</param>
    public RacerPresenter(IView view, ILogic logic)
    {
        this.view = view;
        this.logic = logic;
        view.RacersRequested += Refresh;
        view.AddRacerRequested += Add;
        view.UpdateRacerRequested += Update;
        view.DeleteRacerRequested += Delete;
        view.FastestRacerRequested += ShowFastest;
        view.GroupByWeightRequested += ShowGroups;
    }

    /// <summary>Загружает и отображает полный список гонщиков.</summary>
    public void Refresh()
    {
        try { view.ShowRacers(logic.GetAll().Select(DtoMapper.ToDto).ToList()); }
        catch (Exception ex) { view.ShowMessage(ex.Message, "Ошибка"); }
    }

    private void Add(RacerDto dto)
    {
        Execute(() => { logic.Create(dto.Name, dto.Kart, dto.Speed, dto.WeightClass); Refresh(); });
    }

    private void Update(RacerDto dto)
    {
        Execute(() =>
        {
            if (!logic.Update(dto.Id, dto.Name, dto.Kart, dto.Speed, dto.WeightClass)) view.ShowMessage("Гонщик не найден.");
            else Refresh();
        });
    }

    private void Delete(int id)
    {
        Execute(() =>
        {
            if (!logic.Delete(id)) view.ShowMessage("Гонщик не найден.");
            else Refresh();
        });
    }

    private void ShowFastest() => Execute(() => view.ShowFastestRacer(logic.GetFastestRacer() is { } racer ? DtoMapper.ToDto(racer) : null));

    private void ShowGroups() => Execute(() => view.ShowWeightGroups(
        logic.GroupByWeightClass().ToDictionary(x => x.Key, x => x.Value.Select(DtoMapper.ToDto).ToList())));

    private void Execute(Action action)
    {
        try { action(); }
        catch (ArgumentException ex) { view.ShowMessage(ex.Message, "Проверка данных"); }
        catch (Exception ex) { view.ShowMessage(ex.Message, "Ошибка"); }
    }

    /// <summary>Отписывается от событий представления.</summary>
    public void Dispose()
    {
        view.RacersRequested -= Refresh;
        view.AddRacerRequested -= Add;
        view.UpdateRacerRequested -= Update;
        view.DeleteRacerRequested -= Delete;
        view.FastestRacerRequested -= ShowFastest;
        view.GroupByWeightRequested -= ShowGroups;
    }
}
