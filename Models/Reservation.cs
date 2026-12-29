using System;

namespace Younessidrissiagrnid.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int MemberId { get; set; }
        public Member? Member { get; set; }
        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public bool IsAvailable { get; set; } = false;
    }
}