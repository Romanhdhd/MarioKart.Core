namespace DataAccessLayer
{
    /// <summary>
    /// Определяет способ создания рабочей единицы.
    /// </summary>
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork Create();
    }
}
