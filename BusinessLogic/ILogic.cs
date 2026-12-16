namespace BusinessLogic
{
    // Общий интерфейс для консоли и WinForms.
    /// <summary>
    /// Объединяет операции управления гонщиками и получения статистики для пользовательских представлений.
    /// </summary>
    public interface ILogic : IRacerService, IRacerStatistics
    {
    }
}
