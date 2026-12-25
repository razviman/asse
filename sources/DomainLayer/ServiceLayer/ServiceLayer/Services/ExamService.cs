using DataAccesLibrary.Interfaces;
using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;
using DomainModel.Validators;
using ServiceLayer.Models;

namespace ServiceLayer.Services;

/// <summary>Records the grades received at exams.</summary>
public class ExamService : ServiceBase
{
    private readonly IStudentRepository _students;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AcademicSettings _settings;
    private readonly TimeProvider _clock;

    /// <summary>Initializes a new instance of the <see cref="ExamService"/> class.</summary>
    /// <param name="students">The student repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    /// <param name="settings">The application-wide constants.</param>
    /// <param name="clock">Gives the current day.</param>
    public ExamService(
        IStudentRepository students, IUnitOfWork unitOfWork, AcademicSettings settings, TimeProvider clock)
    {
        Validate(new AcademicSettingsValidator(), settings);
        _students = students;
        _unitOfWork = unitOfWork;
        _settings = settings;
        _clock = clock;
    }

    /// <summary>Records a grade, if the student is allowed to sit the exam.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <param name="courseId">The identifier of the course.</param>
    /// <param name="grade">The grade, from 1 to 10.</param>
    /// <param name="date">The day of the exam.</param>
    public void RecordGrade(int studentId, int courseId, int grade, DateOnly date)
    {
        var exam = new ExamAttempt { Grade = grade, Date = date };
        Validate(new ExamAttemptValidator(), exam);
        if (date > _clock.Today())
        {
            throw Reject("The day of the exam cannot be in the future.");
        }

        var student = Require(_students.GetById(studentId), studentId);
        var enrollment = student.FindEnrollment(courseId)
            ?? throw Reject($"Student {studentId} did not choose course {courseId}.");

        if (enrollment.Course.Prerequisites.Any(p => !student.Satisfies(p, enrollment.Semester.Number, date)))
        {
            throw Reject($"Student {studentId} did not pass all prerequisites of course {courseId}.");
        }

        if (student.HasExamOn(date))
        {
            throw Reject($"Student {studentId} already has an exam on {date:yyyy-MM-dd}.");
        }

        try
        {
            enrollment.RecordExam(exam, _settings);
        }
        catch (BusinessRuleException exception)
        {
            Log.Warn($"Rejected: {exception.Message}");
            throw;
        }

        _unitOfWork.SaveChanges();
        Log.Info($"A grade was recorded for student {studentId} at course {courseId}.");
    }

    /// <summary>Lists all grades of a student, with the day of each exam.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The grades, in chronological order.</returns>
    public IReadOnlyList<GradeRecord> GetGrades(int studentId)
    {
        var student = Require(_students.GetById(studentId), studentId);
        return student.Enrollments
            .SelectMany(e => e.Exams.Select(x => new GradeRecord(e.CourseId, e.Course.Name, x.Grade, x.Date)))
            .OrderBy(g => g.Date)
            .ToList();
    }
}
