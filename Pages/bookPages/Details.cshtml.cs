using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.bookPages;

public class DetailsModel : PageModel
{
    private readonly Constantinescu_Daniela_Lab2Context _context;
    public DetailsModel(Constantinescu_Daniela_Lab2Context context)
    {
        _context = context;
    }

    public book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.book
            .Include(b => b.Publisher)
            .Include(b => b.Author)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (book is null)
        {
            return NotFound();
        }
        else
        {
            Book = book;
        }

        return Page();
    }
}