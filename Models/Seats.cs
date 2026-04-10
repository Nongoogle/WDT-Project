using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Seats
    {
            [Key]
            public int Id { get; set; }
            public int Hall_Id { get; set; }
            public Halls Halls { get; set; }
            public int Row { get; set; }
            public int Number { get; set; }
            public string SeatType { get; set; }

            public ICollection<SeatsLocks> SeatsLock { get; set; }

    }
}
