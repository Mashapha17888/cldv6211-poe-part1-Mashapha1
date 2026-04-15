using Microsoft.EntityFrameworkCore;
using EventEase_POE.Models;

namespace EventEase_POE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Venue>().ToTable("Venue");
            modelBuilder.Entity<Event>().ToTable("Event");
            modelBuilder.Entity<Booking>().ToTable("Booking");

            // ✅ SEED DATA (FIXED)
            modelBuilder.Entity<Venue>().HasData(
                new Venue
                {
                    VenueID = 1,
                    Name = "Main Hall",
                    Location = "Johannesburg",
                    Capacity = 200,
                    ImageURL = "/images/mainhall.jpg"
                },
                new Venue
                {
                    VenueID = 2,
                    Name = "Conference Room",
                    Location = "Sandton",
                    Capacity = 50,
                    ImageURL = "/images/conference.jpg"
                }
            ); // ✅ IMPORTANT: closes HasData

        } // ✅ closes OnModelCreating
    } // ✅ closes AppDbContext
}