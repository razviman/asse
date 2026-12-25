namespace DataAccesLibrary.Interfaces;

/// <summary>Writes all pending changes in a single transaction.</summary>
public interface IUnitOfWork
{
    /// <summary>Saves the pending changes.</summary>
    void SaveChanges();
}
