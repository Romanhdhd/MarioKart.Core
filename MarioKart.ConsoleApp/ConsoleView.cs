using Shared;

namespace MarioKart.ConsoleApp;

/// <summary>Консольное представление: принимает команды пользователя и отображает данные, полученные от презентера.</summary>
public sealed class ConsoleView : IView
{
    public event Action? RacersRequested;
    public event Action<RacerDto>? AddRacerRequested;
    public event Action<RacerDto>? UpdateRacerRequested;
    public event Action<int>? DeleteRacerRequested;
    public event Action? FastestRacerRequested;
    public event Action? GroupByWeightRequested;

    /// <summary>Запускает цикл обработки команд консольного интерфейса.</summary>
    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== MARIO KART MANAGER ===");
            Console.WriteLine("1. Список гонщиков");
            Console.WriteLine("2. Добавить гонщика");
            Console.WriteLine("3. Изменить гонщика");
            Console.WriteLine("4. Удалить гонщика");
            Console.WriteLine("5. Самый быстрый гонщик");
            Console.WriteLine("6. Группировка по весу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");
            switch (Console.ReadLine())
            {
                case "1": RacersRequested?.Invoke(); break;
                case "2": AddRacerRequested?.Invoke(ReadRacer()); break;
                case "3": UpdateRacerRequested?.Invoke(ReadRacer(true)); break;
                case "4": Console.Write("ID: "); if (int.TryParse(Console.ReadLine(), out int id)) DeleteRacerRequested?.Invoke(id); else ShowMessage("Некорректный ID."); break;
                case "5": FastestRacerRequested?.Invoke(); break;
                case "6": GroupByWeightRequested?.Invoke(); break;
                case "0": running = false; break;
                default: ShowMessage("Неизвестная команда."); break;
            }
        }
    }

    private static RacerDto ReadRacer(bool withId = false)
    {
        var dto = new RacerDto();
        if (withId) { Console.Write("ID: "); int.TryParse(Console.ReadLine(), out int id); dto.Id = id; }
        Console.Write("Имя: "); dto.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Карт: "); dto.Kart = Console.ReadLine() ?? string.Empty;
        Console.Write("Скорость: "); int.TryParse(Console.ReadLine(), out int speed); dto.Speed = speed;
        Console.Write("Категория (Light / Medium / Heavy): "); dto.WeightClass = Console.ReadLine() ?? string.Empty;
        return dto;
    }

    /// <summary>Выводит список гонщиков.</summary>
    /// <param name="racers">Список DTO гонщиков.</param>
    public void ShowRacers(List<RacerDto> racers)
    { Console.WriteLine("\n--- Гонщики ---"); if (racers.Count == 0) Console.WriteLine("Список пуст."); foreach (var racer in racers) Console.WriteLine(racer); }

    /// <summary>Выводит сведения о самом быстром гонщике.</summary>
    /// <param name="racer">Самый быстрый гонщик или null.</param>
    public void ShowFastestRacer(RacerDto? racer)
    { ShowMessage(racer == null ? "Список пуст." : $"Самый быстрый: {racer.Name}, скорость: {racer.Speed}, карт: {racer.Kart}", "Лидер"); }

    /// <summary>Выводит группировку гонщиков по весовым категориям.</summary>
    /// <param name="groups">Словарь групп гонщиков.</param>
    public void ShowWeightGroups(Dictionary<string, List<RacerDto>> groups)
    { foreach (var group in groups) { Console.WriteLine($"\nКатегория [{group.Key}]:"); foreach (var racer in group.Value) Console.WriteLine($" - {racer.Name} (скорость: {racer.Speed})"); } if (groups.Count == 0) ShowMessage("Список пуст."); }

    /// <summary>Выводит сообщение пользователю.</summary>
    /// <param name="message">Текст сообщения.</param>
    /// <param name="title">Заголовок сообщения.</param>
    public void ShowMessage(string message, string title = "Информация") => Console.WriteLine($"[{title}] {message}");
}
