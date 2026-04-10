using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class BookingSeats
    {
            [Key]
            public int Id { get; set; }
            public int BookingId { get; set; }
            public Bookings Bookings { get; set; }
            public int SeatId { get; set; }
            public Seats Seats { get; set; }

            public decimal PriceAtBooking { get; set; }
     
    }
}
