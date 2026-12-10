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
    public sealed class UserBookingService
    {
        private readonly IMovieRepository _movieRepo;
        private readonly IScreeningRepository _screeningRepo;
        private readonly IBookingRepository _bookingRepo;
        private readonly DiscountPolicyResolver _discountResolver;

        public UserBookingService(
            IMovieRepository movieRepo,
            IScreeningRepository screeningRepo,
            IBookingRepository bookingRepo,
            DiscountPolicyResolver discountResolver)
        {
            _movieRepo = movieRepo;
            _screeningRepo = screeningRepo;
            _bookingRepo = bookingRepo;
            _discountResolver = discountResolver;
        }

        // 1. Zobaczyć dostępne filmy
        public async Task<IReadOnlyList<MovieDto>> GetAvailableMoviesAsync()
        {
            var movies = await _movieRepo.GetAllAsync(asNoTracking: true);
            return movies.Select(m => new MovieDto(
                m.MovieId,
                m.Title,
                m.RuntimeMinutes,
                m.ReleaseDate,
                m.CriticScore,
                m.AgeRating,
                m.Genre,
                m.Director?.FullName ?? string.Empty,
                m.Cast.Select(c => c.FullName).ToList())).ToList();
        }

        // 2. Zobaczyć seanse danego filmu
        public async Task<IReadOnlyList<ScreeningDto>> GetScreeningsForMovieAsync(int movieId)
        {
            var screenings = await _screeningRepo.GetByMovieIdAsync(movieId, asNoTracking: true);
            return screenings.Select(s => new ScreeningDto(
                s.ScreeningId,
                s.MovieId,
                s.Movie?.Title ?? string.Empty,
                s.HallId,
                s.Hall?.Name ?? string.Empty,
                s.Hall?.Cinema?.Name ?? string.Empty,
                s.StartTime,
                s.Format,
                s.AudioType,
                s.BasePrice)).ToList();
        }

        public async Task<IReadOnlyList<Seat>> GetAvailableSeatsAsync(int screeningId)
        {
            var screening = await _screeningRepo.GetByIdAsync(screeningId, asNoTracking: true)
                ?? throw new KeyNotFoundException($"Screening {screeningId} not found.");

            var hall = await _screeningRepo.GetHallWithSeatsAsync(screening.HallId)
                ?? throw new KeyNotFoundException($"Hall {screening.HallId} not found.");

            var occupiedIds = (await _bookingRepo.GetOccupiedSeatIdsForScreeningAsync(screeningId)).ToHashSet();

            return hall.Seats
                .Where(seat => !occupiedIds.Contains(seat.SeatId))
                .OrderBy(seat => seat.SeatLocation)
                .ToList();
        }

        // 3. Zarezerwować bilet
        public async Task<BookingSummaryDto> BookTicketAsync(
            int screeningId,
            int seatId,
            TicketType ticketType,
            string customerEmail)
        {
            var screening = await _screeningRepo.GetByIdAsync(screeningId, asNoTracking: true)
                ?? throw new KeyNotFoundException($"Screening {screeningId} not found.");

            var hall = await _screeningRepo.GetHallWithSeatsAsync(screening.HallId)
                ?? throw new KeyNotFoundException($"Hall {screening.HallId} not found.");

            var seat = hall.Seats.FirstOrDefault(s => s.SeatId == seatId)
                ?? throw new ArgumentException($"Seat {seatId} does not exist in hall {hall.Name}.");

            var occupiedSeatIds = await _bookingRepo.GetOccupiedSeatIdsForScreeningAsync(screeningId);
            if (occupiedSeatIds.Contains(seatId))
                throw new InvalidOperationException($"Seat {seat.SeatLocation} is already taken for screening #{screeningId}.");

            var finalPrice = _discountResolver.CalculateTicketPrice(screening.BasePrice, ticketType);

            var booking = new Booking
            {
                ScreeningId = screeningId,
                CustomerEmail = customerEmail.Trim(),
                Status = BookingStatus.Reserved,
                Tickets = new List<Ticket>
            {
                new()
                {
                    SeatId = seat.SeatId,
                    Type = ticketType,
                    FinalPrice = finalPrice
                }
            }
            };

            await _bookingRepo.AddAsync(booking);

            return new BookingSummaryDto(
                booking.BookingId,
                screening.ScreeningId,
                screening.Movie.Title,
                hall.Cinema.Name,
                hall.Name,
                screening.StartTime,
                booking.CustomerEmail,
                booking.Status,
                finalPrice,
                new[] { seat.SeatLocation });
        }

        // 4. Anulować bilet / rezerwację
        public async Task CancelTicketAsync(int bookingId)
        {
            var booking = await _bookingRepo.GetByIdAsync(bookingId, asNoTracking: false)
                ?? throw new KeyNotFoundException($"Booking #{bookingId} not found.");

            booking.Cancel();
            await _bookingRepo.UpdateAsync(booking);
        }
    }
}
