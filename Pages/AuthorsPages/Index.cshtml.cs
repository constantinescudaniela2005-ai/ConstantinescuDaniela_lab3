using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.AuthorsPages;

public class IndexModel : PageModel
{
    private readonly Constantinescu_Daniela_Lab2Context _context;

    public IndexModel(Constantinescu_Daniela_Lab2Context context)
    {
        _context = context;
    }

    public IList<Authors> Authors { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Authors = await _context.Authors.ToListAsync();
    }
}
