using System.ComponentModel.DataAnnotations;

namespace Constantinescu_Daniela_Lab2.models
{
    public class Publisher
    {
        public int ID { get; set; }
        public string PublisherName { get; set; }
        [ScaffoldColumn(false)]
        public ICollection<book>? Books { get; set; } //navigation property
    }
}