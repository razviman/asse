using DataAccesLibrary.Interfaces;
using log4net;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary.Repositories;

/// <summary>Saves the changes tracked by the data mapper context.</summary>
public class UnitOfWork : IUnitOfWork
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(UnitOfWork));

    private readonly EducationalSystemContext _context;

    /// <summary>Initializes a new instance of the <see cref="UnitOfWork"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    public UnitOfWork(EducationalSystemContext context) => _context = context;

    /// <inheritdoc />
    public void SaveChanges()
    {
        try
        {
            var rows = _context.SaveChanges();
            Log.Debug($"{rows} rows written.");
        }
        catch (DbUpdateException exception)
        {
            Log.Error("The changes could not be saved.", exception);
            throw;
        }
    }
}
