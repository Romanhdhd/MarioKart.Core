using MarioKart.Model;

namespace BusinessLogic
{
    /// <summary>Основные операции с гонщиками.</summary>
    public interface IRacerService
    {
        Racer Create(string name, string kart, int speed, string weightClass);
        List<Racer> GetAll();
        Racer? GetById(int id);
        bool Update(int id, string newName, string newKart, int newSpeed, string newWeightClass);
        bool Delete(int id);
    }
}
