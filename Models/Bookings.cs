using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Bookings
    {
            [Key]
            public int Id { get; set; }
            public int UserId { get; set; }
            public Users Users { get; set; }
            public int ScreeningId { get; set; }
            public Screening Screening { get; set; }
            public DateTime BookingDate { get; set; }
            public decimal TotalPrice { get; set; }
            public string Status { get; set; }
            public string PaymentMethod { get; set; }

            //optimistic cincurrency control
            public byte[] RowVersion { get; set; }

            public ICollection<BookingSeats> BookingSeat { get; set; }
    }
}
