using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        public int StudentId { get; set; }

        public int BookId { get; set; }

        public DateTime ReservationDate { get; set; }

        public string Status { get; set; }
    }
}