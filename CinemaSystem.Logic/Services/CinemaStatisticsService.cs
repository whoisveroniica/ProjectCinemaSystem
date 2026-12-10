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
    public sealed class CinemaStatisticsService
    {
        private readonly CinemaDbContext _context;

        public CinemaStatisticsService(CinemaDbContext context) => _context = context;

        // Punkt 2: Proste zapytania LINQ (proste statystyki)
        public async Task<SimpleStatisticsDto> GetSimpleStatisticsAsync()
        {
            var totalMovies = await _context.Movies.CountAsync();
            var totalScreenings = await _context.Screenings.CountAsync();
            var activeBookingsCount = await _context.Bookings
                .CountAsync(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired);

            var avgScore = totalMovies > 0
                ? await _context.Movies.AverageAsync(m => m.CriticScore)
                : 0m;

            var avgPrice = totalScreenings > 0
                ? await _context.Screenings.AverageAsync(s => s.BasePrice)
                : 0m;

            return new SimpleStatisticsDto(
                totalMovies,
                totalScreenings,
                activeBookingsCount,
                Math.Round(avgScore, 2),
                Math.Round(avgPrice, 2));
        }

        // Punkt 3: Złożone zapytania LINQ z grupowaniem (GroupBy)
        public async Task<IReadOnlyList<GroupedGenreBookingStatsDto>> GetStatsGroupedByGenreAsync()
        {
            return await _context.Movies
                .SelectMany(m => m.Screenings.Select(s => new { Movie = m, Screening = s }))
                .GroupBy(x => x.Movie.Genre)
                .Select(g => new GroupedGenreBookingStatsDto(
                    g.Key,
                    g.Select(x => x.Screening.ScreeningId).Distinct().Count(),
                    g.SelectMany(x => x.Screening.Bookings)
                        .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired)
                        .SelectMany(b => b.Tickets)
                        .Count(),
                    g.SelectMany(x => x.Screening.Bookings)
                        .Where(b => b.Status != BookingStatus.Cancelled && b.Status != BookingStatus.Expired)
                        .SelectMany(b => b.Tickets)
                        .Sum(t => t.FinalPrice)))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<GroupedCinemaScreeningStatsDto>> GetStatsGroupedByCinemaAsync()
        {
            return await _context.Screenings
                .GroupBy(s => s.Hall.Cinema.Name)
                .Select(g => new GroupedCinemaScreeningStatsDto(
                    g.Key,
                    g.Count(),
                    Math.Round(g.Average(s => s.BasePrice), 2)))
                .ToListAsync();
        }
    }
}
