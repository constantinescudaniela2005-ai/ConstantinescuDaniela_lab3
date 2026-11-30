using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.bookPages;

public class DeleteModel : PageModel
{
    private readonly Constantinescu_Daniela_Lab2Context _context;

    public DeleteModel(Constantinescu_Daniela_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.book
            .Include(m => m.Publisher)
            .Include(m => m.Author)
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.book.FindAsync(id);
        if (book != null)
        {
            Book = book;
            _context.book.Remove(Book);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}