using Lab08.Models;
using Lab08.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab08.Pages.Students;

public class CreateModel : PageModel
{
    private readonly IStudentRepository _repository;

    public CreateModel(IStudentRepository repository)
    {
        _repository = repository;
    }

    [BindProperty]
    public Student Student { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _repository.AddAsync(Student);
        return RedirectToPage("./Index");
    }
}
