using System.ComponentModel.DataAnnotations;

namespace project.Models
{
    public class Movies
    {
            [Key]
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Genre { get; set; }
            public int DurationMinutes { get; set; }
            public string Language { get; set; }
            public DateTime ReleaseDate { get; set; }
            public double Rating { get; set; }
            public bool IsActive { get; set; }
            public string Poster { get; set; }
            public string Trailer { get; set; }

            public ICollection<Screening> Screening { get; set; }
        
    }
}
