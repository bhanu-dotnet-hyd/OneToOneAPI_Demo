using System.ComponentModel.DataAnnotations;

namespace OneToOneAPI_Demo.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        [Required]
        [MinLength(2), MaxLength(100)]
        public string Name { get; set; }

        // Navigation property
        public Passport Passport { get; set; }
    }
}