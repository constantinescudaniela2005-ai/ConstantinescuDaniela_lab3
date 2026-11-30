using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.Pages.bookPages
{
    public class IndexModel : PageModel
    {
        private readonly Constantinescu_Daniela_Lab2Context _context;

        public IndexModel(Constantinescu_Daniela_Lab2Context context)
        {
            _context = context;
        }

        public IList<book> Book { get; set; } = new List<book>();
        public BookData BookD { get; set; } = new();
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            BookD.Books = await _context.book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                var selectedBook = BookD.Books.Single(i => i.ID == id.Value);
                BookD.Categories = selectedBook.BookCategories?
                    .Select(s => s.Category)
                    .Where(c => c != null)! ?? Enumerable.Empty<Category>();
            }
        }
    }
}