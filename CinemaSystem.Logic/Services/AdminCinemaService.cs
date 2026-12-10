using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.DAL;
using CinemaSystem.DTO;
using CinemaSystem.Logic.Pricing;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaSystem.Logic.Services
{
    public sealed class AdminCinemaService
    {
        private readonly IMovieRepository _movieRepo;
        private readonly IScreeningRepository _screeningRepo;
        private readonly IBookingRepository _bookingRepo;

        public AdminCinemaService(
            IMovieRepository movieRepo,
            IScreeningRepository screeningRepo,
            IBookingRepository bookingRepo)
        {
            _movieRepo = movieRepo;
            _screeningRepo = screeningRepo;
            _bookingRepo = bookingRepo;
        }

        // 1. Dodać film
        public async Task<MovieDto> AddMovieAsync(
            string title,
            int runtimeMinutes,
            DateOnly releaseDate,
            string description,
            decimal criticScore,
            string ageRating,
            MovieGenre genre,
            string directorName,
            IEnumerable<string> castNames)
        {
            var director = await _movieRepo.GetOrCreateDirectorAsync(directorName);
            var cast = await _movieRepo.GetOrCreateCastAsync(castNames);

            var movie = new Movie
            {
                Title = title.Trim(),
                RuntimeMinutes = runtimeMinutes,
                ReleaseDate = releaseDate,
                Description = description.Trim(),
                CriticScore = criticScore,
                AgeRating = ageRating.Trim(),
                Genre = genre,
                DirectorId = director!.DirectorId,
                Cast = cast.ToList()
            };

            await _movieRepo.AddAsync(movie);
            return MapMovie(movie);
        }

        // 2. Pokazać filmy
        public async Task<IReadOnlyList<MovieDto>> GetAllMoviesAsync()
        {
            var movies = await _movieRepo.GetAllAsync(asNoTracking: true);
            return movies.Select(MapMovie).ToList();
        }

        // 3. Zaktualizować film
        public async Task UpdateMovieAsync(
            int movieId,
            string title,
            int runtimeMinutes,
            decimal criticScore,
            MovieGenre genre)
        {
            var movie = await _movieRepo.GetByIdAsync(movieId, asNoTracking: false)
                ?? throw new KeyNotFoundException($"Movie with ID {movieId} not found.");

            movie.Title = title.Trim();
            movie.RuntimeMinutes = runtimeMinutes;
            movie.CriticScore = criticScore;
            movie.Genre = genre;

            await _movieRepo.UpdateAsync(movie);
        }

        // 4. Usunąć film
        public async Task DeleteMovieAsync(int movieId)
        {
            _ = await _movieRepo.GetByIdAsync(movieId, asNoTracking: true)
                ?? throw new KeyNotFoundException($"Movie with ID {movieId} not found.");

            await _movieRepo.DeleteAsync(movieId);
        }

        // 5. Dodać seans
        public async Task<ScreeningDto> AddScreeningAsync(
            int movieId,
            int hallId,
            DateTime startTime,
            ScreeningFormat format,
            AudioLanguageType audioType,
            decimal basePrice)
        {
            _ = await _movieRepo.GetByIdAsync(movieId, asNoTracking: true)
                ?? throw new KeyNotFoundException($"Movie {movieId} not found.");
            _ = await _screeningRepo.GetHallWithSeatsAsync(hallId)
                ?? throw new KeyNotFoundException($"Hall {hallId} not found.");

            var screening = new Screening
            {
                MovieId = movieId,
                HallId = hallId,
                StartTime = startTime,
                Format = format,
                AudioType = audioType,
                BasePrice = basePrice
            };

            await _screeningRepo.AddAsync(screening);
            var created = await _screeningRepo.GetByIdAsync(screening.ScreeningId, asNoTracking: true)
                ?? throw new InvalidOperationException("Failed to load created screening.");

            return MapScreening(created);
        }

        // 6. Pokazać seanse
        public async Task<IReadOnlyList<ScreeningDto>> GetAllScreeningsAsync()
        {
            var screenings = await _screeningRepo.GetAllAsync(asNoTracking: true);
            return screenings.Select(MapScreening).ToList();
        }

        // 7. Zaktualizować seans
        public async Task UpdateScreeningAsync(
            int screeningId,
            DateTime startTime,
            ScreeningFormat format,
            AudioLanguageType audioType,
            decimal basePrice)
        {
            var screening = await _screeningRepo.GetByIdAsync(screeningId, asNoTracking: false)
                ?? throw new KeyNotFoundException($"Screening {screeningId} not found.");

            screening.StartTime = startTime;
            screening.Format = format;
            screening.AudioType = audioType;
            screening.BasePrice = basePrice;

            await _screeningRepo.UpdateAsync(screening);
        }

        // 8. Usunąć seans
        public async Task DeleteScreeningAsync(int screeningId)
        {
            _ = await _screeningRepo.GetByIdAsync(screeningId, asNoTracking: true)
                ?? throw new KeyNotFoundException($"Screening {screeningId} not found.");

            await _screeningRepo.DeleteAsync(screeningId);
        }

        // 9. Pokazać aktualne rezerwacje
        public async Task<IReadOnlyList<BookingSummaryDto>> GetCurrentBookingsAsync()
        {
            var bookings = await _bookingRepo.GetAllWithDetailsAsync(asNoTracking: true);
            return bookings
                .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired)
                .Select(MapBooking)
                .ToList();
        }

        private static MovieDto MapMovie(Movie m) => new(
            m.MovieId,
            m.Title,
            m.RuntimeMinutes,
            m.ReleaseDate,
            m.CriticScore,
            m.AgeRating,
            m.Genre,
            m.Director?.FullName ?? string.Empty,
            m.Cast.Select(c => c.FullName).ToList());

        private static ScreeningDto MapScreening(Screening s) => new(
            s.ScreeningId,
            s.MovieId,
            s.Movie?.Title ?? string.Empty,
            s.HallId,
            s.Hall?.Name ?? string.Empty,
            s.Hall?.Cinema?.Name ?? string.Empty,
            s.StartTime,
            s.Format,
            s.AudioType,
            s.BasePrice);

        private static BookingSummaryDto MapBooking(Booking b) => new(
            b.BookingId,
            b.ScreeningId,
            b.Screening?.Movie?.Title ?? string.Empty,
            b.Screening?.Hall?.Cinema?.Name ?? string.Empty,
            b.Screening?.Hall?.Name ?? string.Empty,
            b.Screening?.StartTime ?? default,
            b.CustomerEmail,
            b.Status,
            b.Tickets.Sum(t => t.FinalPrice),
            b.Tickets.Select(t => t.Seat?.SeatLocation ?? $"Seat#{t.SeatId}").ToList());
    }
}
