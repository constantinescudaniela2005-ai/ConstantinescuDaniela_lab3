using Constantinescu_Daniela_Lab2.models;

namespace Constantinescu_Daniela_Lab2.models.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<book> Books { get; set; } = new List<book>();
    }
}