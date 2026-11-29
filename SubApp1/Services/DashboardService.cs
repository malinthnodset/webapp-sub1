using Microsoft.EntityFrameworkCore;
using SubApp1.DAL;
using SubApp1.ViewModels;

//Reads courses, quizzes, questions and the users attempts from the database through QuizDbContext,
//and builds a DashboardViewModel for the DashboardController.

namespace SubApp1.Services;

public class DashboardService
{
    private readonly QuizDbContext _db;
    //(constructor) stores the database context that the service uses to query data.
    public DashboardService(QuizDbContext db) => _db = db;

    //Loads all courses with their quizzes and questions, finds the users best percentage per quiz from their attempts, and maps everything into DashboardViewModel.
    public async Task<DashboardViewModel> GetDashboardAsync(int userId)
    {
        var courses = await _db.Courses
            .AsNoTracking()
            .Include(c => c.Quizzes)
                .ThenInclude(q => q.Questions)
            .ToListAsync();

        var attemptsByQuiz = new Dictionary<int, int>();

        // Best percentage per quiz for this user (best attempt counts)
        var bestByQuiz = new Dictionary<int, double>();

        var attempts = await _db.QuizAttempts
            .AsNoTracking()
            .Include(a => a.Result)
            .Where(a => a.UserId == userId && a.Result != null && a.Result.MaximumPoints > 0)
            .ToListAsync();

        bestByQuiz = attempts
            .GroupBy(a => a.QuizId)
            .ToDictionary(g => g.Key, g => g.Max(a => (double)a.Result!.Percentage));

        attemptsByQuiz = attempts
            .GroupBy(a => a.QuizId)
            .ToDictionary(g => g.Key, g => g.Count());
        
        return new DashboardViewModel
        {
            Courses = courses.Select(c => new CourseSummaryViewModel
            {
                Id = c.Id,
                Code = c.Code,
                Title = c.Name,
                Quizzes = c.Quizzes.Select(q => new QuizSummaryViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    QuestionCount = q.Questions.Count,
                    BestPercentage = bestByQuiz.GetValueOrDefault(q.Id, 0),
                    AttemptCount = attemptsByQuiz.GetValueOrDefault(q.Id, 0)
                }).ToList()
            }).ToList()
        };
    }

    // Filters the dashboard on three parameters at once: search text, course and completion status.
    // Runs in memory because BestPercentage (needed for status) is calculated in C#, not stored in the database.
    public DashboardViewModel ApplyFilters(DashboardViewModel model, string? search, int? courseId, string status)
    {
        var query = search?.Trim() ?? "";

        // Remember the choices so the form shows them after reload
        model.Search = query;
        model.CourseId = courseId;
        model.Status = status;
        model.FiltersUsed = query != "" || courseId != null || status != "all";
        model.AllCourses = model.Courses;

        model.Courses = model.Courses
            // 1) Course dropdown: keep all courses, or only the chosen one
            .Where(c => courseId == null || c.Id == courseId)
            // 2) Search text + status work on the quizzes inside each course
            .Select(c => new CourseSummaryViewModel
            {
                Id = c.Id,
                Code = c.Code, 
                Title = c.Title,
                Quizzes = c.Quizzes
                    .Where(q => query == ""
                                || c.Code.Contains(query, StringComparison.OrdinalIgnoreCase)
                                || c.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                                || q.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                    .Where(q => MatchesStatus(q, status))
                    .ToList()
            })
            // 3) Hide courses with no matching quizzes, but only while filtering
            .Where(c => c.Quizzes.Count > 0 || !model.FiltersUsed)
            .ToList();

        return model;
    }

    // Translates the status dropdown value into a rule; an unknown value shows everything
    private static bool MatchesStatus(QuizSummaryViewModel quiz, string status) => status switch
    {
        "completed"   => quiz.IsCompleted,
        "in-progress" => quiz.HasAttempts && !quiz.IsCompleted,
        "not-started" => !quiz.HasAttempts,
        _             => true
    };
}