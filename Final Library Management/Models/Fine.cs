using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Fine
    {
        [Key]
        public int FineId { get; set; }

        public int StudentId { get; set; }

        public decimal Amount { get; set; }

        public string Reason { get; set; } = string.Empty;

        public bool IsPaid { get; set; }
    }
}