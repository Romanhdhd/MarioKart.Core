using MarioKart.Model;
using Shared;

namespace Presenter;

/// <summary>Преобразует доменные объекты Racer в DTO и обратно.</summary>
internal static class DtoMapper
{
    /// <summary>Преобразует доменного гонщика в объект передачи данных.</summary>
    /// <param name="racer">Доменный объект гонщика.</param>
    /// <returns>DTO с данными гонщика.</returns>
    public static RacerDto ToDto(Racer racer) => new()
    { Id = racer.Id, Name = racer.Name, Kart = racer.Kart, Speed = racer.Speed, WeightClass = racer.WeightClass };

    /// <summary>Преобразует DTO в доменный объект гонщика.</summary>
    /// <param name="dto">Объект передачи данных.</param>
    /// <returns>Доменный объект гонщика.</returns>
    public static Racer ToModel(RacerDto dto) => new()
    { Id = dto.Id, Name = dto.Name, Kart = dto.Kart, Speed = dto.Speed, WeightClass = dto.WeightClass };
}
