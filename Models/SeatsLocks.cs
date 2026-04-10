using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class SeatsLocks
    {
            [Key]
            public int Id { get; set; }
            public int ScreeningId { get; set; }
            public Screening Screening { get; set; }
            public int SeatId { get; set; }
            public Seats Seats { get; set; }
            public int UserId { get; set; }
            public Users Users { get; set; }
            public DateTime ExpiresAt { get; set; }
            public DateTime CreatedAt { get; set; }

            public ICollection<BookingSeats> BookingSeat { get; set; }
    }
}
