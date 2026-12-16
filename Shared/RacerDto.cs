namespace Shared;

/// <summary>Передаёт данные гонщика между слоями приложения без передачи доменной сущности.</summary>
public sealed class RacerDto
{
    /// <summary>Получает или задаёт уникальный идентификатор гонщика.</summary>
    public int Id { get; set; }
    /// <summary>Получает или задаёт имя гонщика.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Получает или задаёт название карта.</summary>
    public string Kart { get; set; } = string.Empty;
    /// <summary>Получает или задаёт показатель скорости.</summary>
    public int Speed { get; set; }
    /// <summary>Получает или задаёт весовую категорию.</summary>
    public string WeightClass { get; set; } = string.Empty;
    /// <summary>Возвращает текстовое представление гонщика.</summary>
    public override string ToString() => $"[{Id}] {Name} | Карт: {Kart} | Скорость: {Speed} | Вес: {WeightClass}";
}
