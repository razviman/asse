using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using DomainModel.Validators;

namespace ServiceLayer.Services;

/// <summary>Manages the discounts for combinations of courses.</summary>
public class DiscountService : ServiceBase
{
    private readonly IDiscountRepository _discounts;
    private readonly ICourseRepository _courses;
    private readonly ISemesterRepository _semesters;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>Initializes a new instance of the <see cref="DiscountService"/> class.</summary>
    /// <param name="discounts">The discount repository.</param>
    /// <param name="courses">The course repository.</param>
    /// <param name="semesters">The semester repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    public DiscountService(
        IDiscountRepository discounts,
        ICourseRepository courses,
        ISemesterRepository semesters,
        IUnitOfWork unitOfWork)
    {
        _discounts = discounts;
        _courses = courses;
        _semesters = semesters;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Adds a discount. It applies to courses chosen from now on.</summary>
    /// <param name="name">The unique name.</param>
    /// <param name="percentage">The percentage taken off each course.</param>
    /// <param name="courseIds">The combination of courses.</param>
    /// <returns>The new discount.</returns>
    public CourseDiscount AddDiscount(string name, decimal percentage, IEnumerable<int> courseIds)
    {
        var discount = new CourseDiscount
        {
            Name = name,
            Percentage = percentage,
            Courses = RequireCourses(_courses, courseIds),
        };
        Validate(new CourseDiscountValidator(), discount);

        if (_discounts.NameExists(name))
        {
            throw Reject($"A discount named '{name}' already exists.");
        }

        if (!_semesters.GetAll().Any(s => discount.Courses.All(c => s.Offers(c.Id))))
        {
            throw Reject("The courses of a combination must be offered together in at least one semester.");
        }

        _discounts.Add(discount);
        _unitOfWork.SaveChanges();
        Log.Info($"Discount {discount.Id} of {percentage}% was added.");
        return discount;
    }

    /// <summary>Gets all discounts.</summary>
    /// <returns>The discounts.</returns>
    public IReadOnlyList<CourseDiscount> GetDiscounts() => _discounts.GetAll();
}
