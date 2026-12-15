using Lab08.Models;
using Lab08.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab08.Pages.Students;

public class DetailsModel : PageModel
{
    private readonly IStudentRepository _repository;

    public DetailsModel(IStudentRepository repository)
    {
        _repository = repository;
    }

    public Student Student { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        Student = student;
        return Page();
    }
}
