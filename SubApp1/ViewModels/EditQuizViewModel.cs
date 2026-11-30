using System.ComponentModel.DataAnnotations;

namespace SubApp1.ViewModels;

public class EditQuizViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Quiz must have a name")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
}