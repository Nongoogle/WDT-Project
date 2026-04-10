using Microsoft.EntityFrameworkCore;

namespace project.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }
        public DbSet<Users> users { get; set; }
        public DbSet<Bookings> bookings { get; set; }
        public DbSet<BookingSeats> bookingSeats { get; set; }
        public DbSet<Seats> seats { get; set; }
        public DbSet<Halls> halls { get; set; }
        public DbSet<SeatsLocks> seatsLocks { get; set; }
        public DbSet<Screening> screenings { get; set; }
        public DbSet<Movies> movies { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<SeatsLocks>()
                .HasOne(sl => sl.Seats)
                .WithMany(s => s.SeatsLock)
                .HasForeignKey(sl => sl.SeatId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SeatsLocks>()
                .HasOne(sl => sl.Users)
                .WithMany(u => u.SeatsLock)
                .HasForeignKey(sl => sl.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SeatsLocks>()
                .HasOne(sl => sl.Screening)
                .WithMany(sc => sc.SeatLock)
                .HasForeignKey(sl => sl.ScreeningId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BookingSeats>()
                .HasOne(bs => bs.Bookings)
                .WithMany(b => b.BookingSeat)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
