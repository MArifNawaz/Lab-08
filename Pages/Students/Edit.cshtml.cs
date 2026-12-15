using Lab08.Models;
using Lab08.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab08.Pages.Students;

public class EditModel : PageModel
{
    private readonly IStudentRepository _repository;

    public EditModel(IStudentRepository repository)
    {
        _repository = repository;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var exists = await _repository.ExistsAsync(Student.Id);
        if (!exists)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(Student);
        return RedirectToPage("./Index");
    }
}
