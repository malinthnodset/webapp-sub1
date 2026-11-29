using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SubApp1.Services;
using SubApp1.ViewModels;
using SubApp1.Models;

// Handles the "Dashboard page" by asking DashboardService for the data and passing the result to the Index.cshtml.

namespace SubApp1.Controllers;

[Authorize]     // If the user tries to access the dashboard without being logged in, they get redirected to the Login-path; fail-safe default and complete mediation
// (constructor) receives the DashboardService and logger through dependency injection, 
// and stores them in private fields for use in the Index action method.
public class DashboardController : Controller
{
    private readonly DashboardService _service;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(DashboardService service, ILogger<DashboardController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Asks for the service for the dashboard data, and passes it to the view. If an error occurs, logs it and shows an error message.
    // Model binding: ?search=...&courseId=...&status=... from the URL arrive as these parameters (names must match the form fields)
    public async Task<IActionResult> Index(string? search, int? courseId, string status = "all")
    {
        try
        {
            // var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
                return Challenge();
            
            var model = await _service.GetDashboardAsync(userId);
            model = _service.ApplyFilters(model, search, courseId, status);

            model.IsTeacher = User.IsInRole(nameof(Role.TEACHER));
            model.IsStudent = User.IsInRole(nameof(Role.STUDENT));
            // TODO double check this with auth


            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load dashboard");
            TempData["Error"] = "Could not load the dashboard. Please try again.";
            return View(new DashboardViewModel());
        }
    }
}