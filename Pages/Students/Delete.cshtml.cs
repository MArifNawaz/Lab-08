using Lab08.Models;
using Lab08.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab08.Pages.Students;

public class DeleteModel : PageModel
{
    private readonly IStudentRepository _repository;

    public DeleteModel(IStudentRepository repository)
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
        await _repository.DeleteAsync(Student.Id);
        return RedirectToPage("./Index");
    }
}
