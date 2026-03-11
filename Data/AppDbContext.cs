using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data.Models;

namespace TrainBooking.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Gender)
                      .HasConversion<string>();

                entity.Property(e => e.UserType)
                      .HasConversion<string>();
            });

            modelBuilder.Entity<Passenger>(entity =>
            {
                entity.Property(e => e.Gender)
                      .HasConversion<string>();
                entity.Property(e => e.PassengerType)
                      .HasConversion<string>();
            });

            modelBuilder.Entity<TrainRoute>(entity =>
            {
                // Configure StartStation relationship
                entity.HasOne(e => e.StartStation)
                    .WithMany(s => s.RoutesStartingHere)
                    .HasForeignKey(e => e.StartStationCode)
                    .OnDelete(DeleteBehavior.Restrict); // avoid cascade delete issues

                // Configure EndStation relationship
                entity.HasOne(e => e.EndStation)
                    .WithMany(s => s.RoutesEndingHere)
                    .HasForeignKey(e => e.EndStationCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.Property(t => t.Status)
                    .HasConversion<string>();

                entity.HasOne(t => t.FromStn)
                    .WithMany()
                    .HasForeignKey(s => s.FromStationCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.ToStn)
                    .WithMany()
                    .HasForeignKey(t => t.ToStationCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrainSchedule>(entity =>
            {
                entity.HasKey(e => new { e.TrainNo, e.StationCode, e.StopNo });
            });

        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Station> Stations { get; set; }
        public DbSet<TrainRoute> Routes { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TrainSchedule> RegularTrainSchedules { get; set; }
        public DbSet<ClassType> ClassTypes { get; set; }
    }
}