using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CS392Midterm.Pages.Chatbot;

public class IndexModel : PageModel
{
    private readonly AIService _aiService;

    public IndexModel(AIService aiService)
    {
        _aiService = aiService;
    }

    [BindProperty]
    public string Question { get; set; } = "";

    public string Answer { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        Answer = await _aiService.AskQuestionAsync(Question);
        return Page();
    }
}
