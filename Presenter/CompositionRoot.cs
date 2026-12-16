using BusinessLogic;
using Microsoft.Extensions.DependencyInjection;
using Shared;

namespace Presenter;

/// <summary>Собирает зависимости приложения и подключает выбранное представление к презентеру.</summary>
public static class CompositionRoot
{
    /// <summary>Создаёт контейнер, бизнес-логику и презентер для выбранного представления.</summary>
    /// <param name="view">Консольное или оконное представление.</param>
    /// <param name="useDapper">Признак использования Dapper вместо Entity Framework.</param>
    /// <returns>Сеанс, освобождающий презентер и контейнер зависимостей.</returns>
    public static IDisposable Connect(IView view, bool useDapper = false)
    {
        var container = SimpleConfigModule.CreateContainer(useDapper);
        var logic = container.GetRequiredService<ILogic>();
        var presenter = new RacerPresenter(view, logic);
        try
        {
            presenter.Refresh();
            return new PresentationSession(container, presenter);
        }
        catch { presenter.Dispose(); container.Dispose(); throw; }
    }

    private sealed class PresentationSession : IDisposable
    {
        private readonly ServiceProvider container;
        private readonly IDisposable presenter;
        public PresentationSession(ServiceProvider container, IDisposable presenter)
        { this.container = container; this.presenter = presenter; }
        public void Dispose() { presenter.Dispose(); container.Dispose(); }
    }
}
