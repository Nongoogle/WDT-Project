using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Halls
    {
            [Key]
            public int Id { get; set; }
            public string Name { get; set; }
            public string HallType { get; set; }
            public int TotalRows { get; set; }
            public int SeatsPerRow { get; set; }

            public ICollection<Seats> Seat { get; set; }
            public ICollection<Screening> Screening { get; set; }
    }
}
