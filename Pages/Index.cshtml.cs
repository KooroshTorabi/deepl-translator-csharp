using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TranslateWebPage.Services;

namespace TranslateWebPage.Pages;

public class IndexModel : PageModel
{
    private readonly TranslateService _translateService;

    public IndexModel(TranslateService translateService)
    {
        _translateService = translateService;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostTranslateAjaxAsync()
    {
        Console.WriteLine("AJAX HIT!");
        
        try
        {
            var inputText = Request.Form["inputText"].ToString();
            Console.WriteLine($"Input: '{inputText}'");
            
            if (string.IsNullOrWhiteSpace(inputText))
                return new JsonResult(new { translatedText = "Input text is empty" });

            var result = await _translateService.TranslateAsync(inputText, "DE");
            Console.WriteLine($"Output: '{result}'");
            
            return new JsonResult(new { translatedText = result });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return new JsonResult(new { translatedText = "Server error" });
        }
    }
}
