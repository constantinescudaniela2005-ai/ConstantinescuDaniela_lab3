namespace Constantinescu_Daniela_Lab2.models
{
    public class BookData
    {
        public IEnumerable<book> Books { get; set; } = new List<book>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}
   

