using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace CinemaSystem.DAL
{
    public sealed class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options) { }

        public DbSet<Cinema> Cinemas => Set<Cinema>();
        public DbSet<Hall> Halls => Set<Hall>();
        public DbSet<Seat> Seats => Set<Seat>();
        public DbSet<Director> Directors => Set<Director>();
        public DbSet<CastMember> CastMembers => Set<CastMember>();
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Screening> Screenings => Set<Screening>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Ticket> Tickets => Set<Ticket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cinema --* Hall (Kompozycja)
            modelBuilder.Entity<Cinema>()
                .HasMany(c => c.Halls)
                .WithOne(h => h.Cinema)
                .HasForeignKey(h => h.CinemaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Hall --* Seat (Kompozycja)
            modelBuilder.Entity<Hall>()
                .HasMany(h => h.Seats)
                .WithOne(s => s.Hall)
                .HasForeignKey(s => s.HallId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Seat>()
                .HasIndex(s => new { s.HallId, s.SeatLocation })
                .IsUnique();

            // Director 1--* Movie
            modelBuilder.Entity<Director>()
                .HasMany(d => d.Movies)
                .WithOne(m => m.Director)
                .HasForeignKey(m => m.DirectorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Movie *--* CastMember
            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Cast)
                .WithMany(c => c.Movies)
                .UsingEntity(j => j.ToTable("MovieCast"));

            // Hall 1--* Screening
            modelBuilder.Entity<Hall>()
                .HasMany(h => h.Screenings)
                .WithOne(s => s.Hall)
                .HasForeignKey(s => s.HallId)
                .OnDelete(DeleteBehavior.Restrict);

            // Movie 1--* Screening
            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Screenings)
                .WithOne(s => s.Movie)
                .HasForeignKey(s => s.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            // Screening 1--* Booking
            modelBuilder.Entity<Screening>()
                .HasMany(sc => sc.Bookings)
                .WithOne(b => b.Screening)
                .HasForeignKey(b => b.ScreeningId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking --* Ticket (Kompozycja)
            modelBuilder.Entity<Booking>()
                .HasMany(b => b.Tickets)
                .WithOne(t => t.Booking)
                .HasForeignKey(t => t.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seat 1--* Ticket
            modelBuilder.Entity<Seat>()
                .HasMany(s => s.Tickets)
                .WithOne(t => t.Seat)
                .HasForeignKey(t => t.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            SeedInitialData(modelBuilder);
        }

        private static void SeedInitialData(ModelBuilder modelBuilder)
        {
            var fixedDate = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Cinema>().HasData(
                new Cinema { CinemaId = 1, Name = "Cinema City Jezyce", Address = "ul. Dabrowskiego 1, Poznan", CreatedAt = fixedDate },
                new Cinema { CinemaId = 2, Name = "Multikino Centrum", Address = "ul. Krolowej Jadwigi 51, Poznan", CreatedAt = fixedDate }
            );

            modelBuilder.Entity<Hall>().HasData(
                new Hall { HallId = 1, CinemaId = 1, Name = "Sala 1", CreatedAt = fixedDate },
                new Hall { HallId = 2, CinemaId = 2, Name = "Sala A", CreatedAt = fixedDate }
            );

            modelBuilder.Entity<Seat>().HasData(
                new Seat { SeatId = 1, HallId = 1, SeatLocation = "A1", Type = SeatType.Standard, CreatedAt = fixedDate },
                new Seat { SeatId = 2, HallId = 1, SeatLocation = "A2", Type = SeatType.Standard, CreatedAt = fixedDate },
                new Seat { SeatId = 3, HallId = 1, SeatLocation = "A3", Type = SeatType.Disabled, CreatedAt = fixedDate },
                new Seat { SeatId = 4, HallId = 2, SeatLocation = "B1", Type = SeatType.Standard, CreatedAt = fixedDate },
                new Seat { SeatId = 5, HallId = 2, SeatLocation = "B2", Type = SeatType.Standard, CreatedAt = fixedDate }
            );

            modelBuilder.Entity<Director>().HasData(
                new Director { DirectorId = 1, FullName = "Christopher Nolan", CreatedAt = fixedDate },
                new Director { DirectorId = 2, FullName = "Denis Villeneuve", CreatedAt = fixedDate }
            );

            modelBuilder.Entity<CastMember>().HasData(
                new CastMember { CastMemberId = 1, FullName = "Cillian Murphy", CreatedAt = fixedDate },
                new CastMember { CastMemberId = 2, FullName = "Timothee Chalamet", CreatedAt = fixedDate }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    DirectorId = 1,
                    Title = "Incepcja",
                    RuntimeMinutes = 148,
                    ReleaseDate = new DateOnly(2010, 7, 16),
                    Description = "Zlodziej snów podejmuje sie ostatniego zlecenia.",
                    CriticScore = 8.8m,
                    AgeRating = "PG-13",
                    Genre = MovieGenre.SciFi,
                    PosterUrl = "https://example.com/inception.jpg",
                    TrailerUrl = "https://example.com/inception-trailer",
                    CreatedAt = fixedDate
                },
                new Movie
                {
                    MovieId = 2,
                    DirectorId = 2,
                    Title = "Diuna",
                    RuntimeMinutes = 155,
                    ReleaseDate = new DateOnly(2021, 10, 22),
                    Description = "Walka o przyprawe na pustynnej planecie Arrakis.",
                    CriticScore = 8.2m,
                    AgeRating = "PG-13",
                    Genre = MovieGenre.SciFi,
                    PosterUrl = "https://example.com/dune.jpg",
                    TrailerUrl = "https://example.com/dune-trailer",
                    CreatedAt = fixedDate
                }
            );

            modelBuilder.Entity<Screening>().HasData(
                new Screening
                {
                    ScreeningId = 1,
                    MovieId = 1,
                    HallId = 1,
                    StartTime = new DateTime(2026, 12, 15, 18, 0, 0),
                    Format = ScreeningFormat.TwoD,
                    AudioType = AudioLanguageType.Subbed,
                    BasePrice = 30.00m,
                    CreatedAt = fixedDate
                },
                new Screening
                {
                    ScreeningId = 2,
                    MovieId = 2,
                    HallId = 2,
                    StartTime = new DateTime(2026, 12, 15, 20, 0, 0),
                    Format = ScreeningFormat.ThreeD,
                    AudioType = AudioLanguageType.Dubbed,
                    BasePrice = 36.00m,
                    CreatedAt = fixedDate
                }
            );
        }
    }
}
