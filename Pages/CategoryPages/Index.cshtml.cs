using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Constantinescu_Daniela_Lab2.models;
using Constantinescu_Daniela_Lab2.models.ViewModels;

namespace Constantinescu_Daniela_Lab2.Pages.CategoryPages
{
    public class IndexModel : PageModel
    {
        private readonly Constantinescu_Daniela_Lab2Context _context;

        public IndexModel(Constantinescu_Daniela_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
        public CategoryIndexData CategoryData { get; set; } = new();
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            Category = CategoryData.Categories.ToList();

            if (id != null)
            {
                CategoryID = id.Value;
                Category? selectedCategory = CategoryData.Categories
                    .FirstOrDefault(c => c.ID == id.Value);

                if (selectedCategory != null)
                {
                    CategoryData.Books = selectedCategory.BookCategories
                        .Where(bc => bc.Book != null)
                        .Select(bc => bc.Book!)
                        .OrderBy(b => b.Title)
                        .ToList();
                }
            }
        }
    }
}