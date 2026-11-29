namespace SubApp1.ViewModels;

//Defines the data shapes (DashboardViewModel, CourseSummaryViewModel, QuizSummaryViewModel) '
// that carry the dashboard data from the service to the view, including the "checkmarks" completion logic


//Holds the list of courses passed to the dashboard view.
public class DashboardViewModel
{
    public List<CourseSummaryViewModel> Courses { get; set; } = new();

    // Indicates whether the current user is a teacher or a student
    public bool IsTeacher { get; set; }
    public bool IsStudent { get; set; }

    // User's filter choices, sent back to the view so the form keeps its values
    public string? Search { get; set; }
    public int? CourseId { get; set; } // null = "All courses"
    public string Status { get; set; } = "all"; // "all", "completed", "in-progress" or "not-started"
    public bool FiltersUsed { get; set; } // shows the Reset button and the "no match" message

    // All courses for the dropdown, so it still lists every course while filtering
    public List<CourseSummaryViewModel> AllCourses { get; set; } = new();
}

// Course-info
public class CourseSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    //returns the number of quizzes in the course
    public int QuizCount => Quizzes.Count;
    //returns true if the course has at least one quiz and all quizzes are completed
    public bool IsCompleted => Quizzes.Count > 0 && Quizzes.All(q => q.IsCompleted);
    public List<QuizSummaryViewModel> Quizzes { get; set; } = new();
    public string Code { get; set; } = ""; // e.g. "ITPE3200", shown in bold like Subapp 2
}

// Quiz info
public class QuizSummaryViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int QuestionCount { get; set; }
    public double BestPercentage { get; set; }   // 0-100
    //returns true if the best percentage is 60 or higher
    public int AttemptCount { get; set; }
    public bool IsCompleted => BestPercentage >= 60;
    public bool HasAttempts => AttemptCount > 0;

}
