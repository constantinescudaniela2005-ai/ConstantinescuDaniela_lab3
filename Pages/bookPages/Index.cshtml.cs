using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.bookPages;

public class IndexModel : PageModel
{
    private readonly Constantinescu_Daniela_Lab2Context _context;

    public IndexModel(Constantinescu_Daniela_Lab2Context context)
    {
        _context = context;
    }

    public IList<book> Book { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Book = await _context.book
            .Include(b => b.Publisher)
            .Include(b => b.Author)
            .ToListAsync();
    }
}