using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Screening
    {
            [Key]
            public int Id { get; set; }
            public int MovieId { get; set; }
            public Movies Movies { get; set; }
            public int Hall_Id { get; set; }
            public Halls Halls { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public decimal BasePrice { get; set; }
            public string Subtitle { get; set; }

            public ICollection<Bookings> Booking { get; set; }
            public ICollection<SeatsLocks> SeatLock { get; set; }
    }
}
