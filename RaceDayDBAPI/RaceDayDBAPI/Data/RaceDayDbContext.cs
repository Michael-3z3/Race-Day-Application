using Microsoft.EntityFrameworkCore;
using RaceDayDBAPI.Models;
namespace RaceDayDBAPI.Data
{
    public class RaceDayDbContext : DbContext
    {
        public RaceDayDbContext(DbContextOptions<RaceDayDbContext> options) : base(options) { }
        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EventCategories> EventCategories { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Result> Results { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Organiser> Organisers { get; set; }
        public DbSet<Users> Users { get; set; }

        // Ensure enum UserRole is stored as its string name in the database so it matches the NVARCHAR Role column
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Organiser>().ToTable("Organiser");

            // Map Users.Role (enum) to its string representation in the database (e.g., 'Admin')
            modelBuilder.Entity<Users>()
                .Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Participant>()
                .Property(participant => participant.Gender)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Category>()
                .Property(category => category.TransportType)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Event>().ToTable("Event");
            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<EventCategories>().ToTable("EventCategories");
            modelBuilder.Entity<Enrollment>().ToTable("Enrollment");
            modelBuilder.Entity<Booking>().ToTable("Booking");
            modelBuilder.Entity<Location>().ToTable("Location");
            modelBuilder.Entity<Result>().ToTable("Result");
            modelBuilder.Entity<Participant>().ToTable("Participant");
            base.OnModelCreating(modelBuilder);
        }
    }

}

