using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Location { get; set; }

        public string ContactNumber { get; set; }

        public string OpeningHours { get; set; }
    }
}