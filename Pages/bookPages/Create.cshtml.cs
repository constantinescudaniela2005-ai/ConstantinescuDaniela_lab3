using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.bookPages;

public class CreateModel : PageModel
{
    private readonly Constantinescu_Daniela_Lab2Context _context;

    public CreateModel(Constantinescu_Daniela_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
        ViewData["AuthorID"] = new SelectList(_context.Authors, "ID", "FullName");
        return Page();
    }

    [BindProperty]
    public book Book { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        _context.book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}