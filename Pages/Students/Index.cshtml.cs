using Lab08.Models;
using Lab08.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab08.Pages.Students;

public class IndexModel : PageModel
{
    private readonly IStudentRepository _repository;

    public IndexModel(IStudentRepository repository)
    {
        _repository = repository;
    }

    public IList<Student> Students { get; set; } = new List<Student>();

    public async Task OnGetAsync()
    {
        Students = await _repository.GetAllAsync();
    }
}
