using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary.Repositories;

/// <summary>Reads and writes discounts through the data mapper.</summary>
public class DiscountRepository : IDiscountRepository
{
    private readonly EducationalSystemContext _context;

    /// <summary>Initializes a new instance of the <see cref="DiscountRepository"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    public DiscountRepository(EducationalSystemContext context) => _context = context;

    /// <inheritdoc />
    public void Add(CourseDiscount discount) => _context.Discounts.Add(discount);

    /// <inheritdoc />
    public IReadOnlyList<CourseDiscount> GetAll() =>
        _context.Discounts.Include(d => d.Courses).OrderBy(d => d.Name).ToList();

    /// <inheritdoc />
    public bool NameExists(string name) => _context.Discounts.Any(d => d.Name == name);
}
