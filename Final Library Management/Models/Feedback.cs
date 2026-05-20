using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }

        public int StudentId { get; set; }

        public int BookId { get; set; }

        public string Comment { get; set; }

        public int Rating { get; set; }
    }
}