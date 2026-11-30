using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Constantinescu_Daniela_Lab2.models
{
    public class Authors
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Display(Name = "Full Name")]
        public string FullName => $"{FirstName} {LastName}".Trim();

        public ICollection<book>? Books { get; set; }
    }
}