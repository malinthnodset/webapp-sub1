using SubApp1.Models;
using SubApp1.DAL;
using SubApp1.Services;
using SubApp1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SubApp1.Controllers;

[Authorize]     //If the user tries to access the quiz page without being logged in, they get redirected to the Login-path; fail-safe default and complete mediation
public class QuizController : Controller
{
    // dependency injection - controller looks to interface repository files, and the service
    private readonly IQuizRepository _quizRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IQuizService _quizService;
    private readonly ILogger<QuizController> _logger;

    public QuizController(IQuizRepository quizRepository, IQuizService quizService, ILogger<QuizController> logger, ICourseRepository courseRepository)
    {
        _quizRepository = quizRepository;
        _quizService = quizService;
        _logger = logger;
        _courseRepository = courseRepository;
    }

    // CREATE QUIZ
    [Authorize(Roles = "TEACHER")] // Sørger for at det kun er lærere som kan nå denne siden, til og med når den er direkte skrevet inn i URL.
    [HttpGet] // Creation form
    public async Task<IActionResult> Create()
    {
        var vm = new CreateQuizViewModel();
        // for loop to start with 3 questions upon creation - more can be added in UI
        for (int i = 0; i < 3; i++)
        {
            vm.Question.Add(new Question());
        }
        await LoadCourses(vm);
        return View(vm);
    }

    // Submit the form to create the quiz
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TEACHER")]
    public async Task<IActionResult> Create(CreateQuizViewModel vm)
    {

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }

        if (vm.CourseId.HasValue && !await _courseRepository.CourseExists(vm.CourseId.Value))
        {
            ModelState.AddModelError(nameof(vm.CourseId), "Choose an existing course.");
        }

        if (ModelState.IsValid)
        {
            var quiz = new Quiz
            {
                Title = vm.Title,
                Description = vm.Description,
                CourseId = vm.CourseId.GetValueOrDefault(),
                CreatedByUserId = userId.Value,

                // the questions
                Questions = vm.Question.Select((q, i) => new QuizQuestion
                {
                    Prompt = q.Prompt.Trim(), // trims whitespace before grading
                    CorrectAnswer = q.CorrectAnswer.Trim(), // trims whitespace of correct answer
                    Points = q.Points,
                    Order = i + 1 // to make it start with Q1 instead of Q0
                }).ToList()
            };

            bool returnOk = await _quizRepository.Create(quiz);
            if (returnOk)
            {
                return RedirectToAction("Index", "Dashboard");  // Index method in Dashboard controller
            }
        }
        // if modelstat invalid or creation in db failed
        _logger.LogWarning("[QuizController] Quiz creation failed {@vm}", vm);
        await LoadCourses(vm);       // dropdown list isn't posted back, so this reloads it
        return View(vm);           // redisplay with the user's input and error messages
    }

    // TODO: GET - UPDATE: QUIZ
    [HttpGet]
    [Authorize(Roles = "TEACHER")] // Sørger for at det kun er lærere som kan nå denne siden, til og med når den er direkte skrevet inn i URL.
    public async Task<IActionResult> Edit(int id)
    {
        var quiz = await _quizRepository.GetQuizById(id);
        if (quiz == null)
        {
            _logger.LogWarning("Edit requested for quiz {@id}, but it was not found", id);
            return NotFound();
        }

        var vm = new EditQuizViewModel
        {
            Id = quiz.Id,
            Title = quiz.Title
        };
        return View(vm);
    }

    // UPDATE - POST: /Quiz/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TEACHER")]
    public async Task<IActionResult> Edit(EditQuizViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var quizHeader = new Quiz
            {
                Id = vm.Id,
                Title = vm.Title
            };
            bool returnOk = await _quizRepository.Update(quizHeader);
            if (returnOk)
            {
                _logger.LogInformation("Quiz {@quiz} was updated", quizHeader);
                return RedirectToAction("Index", "Dashboard");
            }
        }
        _logger.LogWarning("Quiz update failed for quiz {@vm}", vm);
        return View(vm);
    }



    // DELETE QUIZ
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "TEACHER")]
    public async Task<IActionResult> Delete(int id)
    {
        bool returnOk = await _quizRepository.Delete(id);
        if (returnOk)
        {
            _logger.LogInformation("[QuizController] Quiz {@id} was deleted", id);
            return RedirectToAction("Index", "Dashboard");
        }
        _logger.LogWarning("[QuizController] Quiz deletion failed for quiz {@id}", id);
        return RedirectToAction("Index", "Dashboard");
    }

    // Helper method - Used by drop down menu on the create quiz-page
    private async Task LoadCourses(CreateQuizViewModel vm)
    {
        var courses = await _courseRepository.GetAllCourses() ?? new List<Course>(); // if null, return empty list
        vm.Courses = new SelectList(courses, "Id", "Code");
    }

    // Helper method - reads the logged-in user's id from their claims (null if missing or invalid)
    private int? GetCurrentUserId()
    {
        var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idString, out var id) ? id : null;
    }


    // TAKE QUIZ
    [HttpGet]
    public async Task<IActionResult> Take(int id)
    {
        var quiz = await _quizService.GetQuizToTakeAsync(id);
        if (quiz == null)
        {
            _logger.LogError("[QuizController] Quiz id {@quiz} not found", id);
            return NotFound();
        }
        return View(quiz);
    }

    // Validate, grade and display results
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(TakeQuizViewModel submission)
    {
        var quiz = await _quizService.GetQuizToTakeAsync(submission.QuizId);
        if (quiz is null)
        {
            _logger.LogError("[QuizController] Quiz id {QuizId} for submission not found", submission.QuizId);
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[QuizController] Quiz submission {QuizId} failed. Modelstate not valid.", submission.QuizId);

            // Preserve answers when reloading quiz to display validation errors
            foreach (var question in quiz.Questions)
            {
                // find a submission with the same question id as the quiz' question id
                var match = submission.Questions? // make the whole expression null if there's nothing posted
                    .FirstOrDefault(answer => answer.QuestionId == question.QuestionId);

                // if match != null, store the answer so it can be redisplayed
                question.SubmittedAnswer = match?.SubmittedAnswer;
            }

            return View("Take", quiz);
        }

        // If modelstate is valid, save and grade the attempt:

        // If modelstate is valid, save and grade the attempt:
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }

        var result = await _quizService.GradeQuizAsync(submission, userId.Value);
        // var result = await _quizService.GradeQuizAsync(submission, userId);
        if (result == null)
        {
            _logger.LogWarning("[QuizController] Invalid submission for quiz {QuizId}", submission);
            return BadRequest();
        }
        // Carry the unlock info across redirect. TempData lives for exactly one request. 
        if (result.CatJustFreed)
        {
            TempData["CatFreed"] = true;
        }
        if (result.NewFurnitureName is not null)
        {
            TempData["NewFurnitureName"] = result.NewFurnitureName;
            TempData["NewFurnitureSlug"] = result.NewFurnitureSlug;
        }

        // Refreshing the result page does not submit the quiz again
        return RedirectToAction("Result", new { id = submission.QuizId });
    }

    // Dashboard: SHOW LATEST RESULT: open past results without retaking the quiz
    [HttpGet]
    public async Task<IActionResult> Result(int id)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }
        var result = await _quizService.GetLatestResultAsync(id, userId.Value);

        if (result == null)
        {
            _logger.LogWarning("[QuizController] No attempts found for quiz {QuizId}", id);
            return RedirectToAction("Take", new { id });   // no attempt yet -> take the quiz
        }
        return View(result);
    }


}