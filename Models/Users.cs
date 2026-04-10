using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Users
    {
            [Key]
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string PasswordHash { get; set; } 
            public string PasswordSalt { get; set; }

            public ICollection<Bookings> Booking { get; set; }
            public ICollection<SeatsLocks> SeatsLock { get; set; }
        
    }
}
