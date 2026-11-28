using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SubApp1.Services;
using SubApp1.ViewModels;


namespace SubApp1.ViewComponents;

public class SceneViewComponent : ViewComponent
{    
    private readonly IFurnitureService _furnitureService;

    public SceneViewComponent(IFurnitureService furnitureService)
    {
        _furnitureService = furnitureService;
    }
    public async Task<IViewComponentResult> InvokeAsync()
    {
        
        // Logged out: cat in its box empty room
        if (UserClaimsPrincipal.Identity?.IsAuthenticated != true)
        {
            return View(new SceneViewModel());
        }
        
        // Read the logged-in user's id from their claims and convert it to an int
        var userIdString = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdString, out var userId))
        {
            return View(new SceneViewModel()); // fail safe: treat as logged out
        }

        var model = await _furnitureService.GetSceneAsync(userId);
        return View(model);

    }

}