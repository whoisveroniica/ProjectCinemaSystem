using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaSystem.DAL.Repositories
{
    public sealed class EfBookingRepository : IBookingRepository
    {
        private readonly CinemaDbContext _context;

        public EfBookingRepository(CinemaDbContext context) => _context = context;

        public async Task<Booking?> GetByIdAsync(int bookingId, bool asNoTracking = false)
        {
            var query = _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.Seat)
                .Include(b => b.Screening)
                .ThenInclude(s => s.Movie)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(bool asNoTracking = true)
        {
            var query = _context.Bookings
                .Include(b => b.Tickets)
                .ThenInclude(t => t.Seat)
                .Include(b => b.Screening)
                .ThenInclude(s => s.Movie)
                .Include(b => b.Screening)
                .ThenInclude(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.OrderByDescending(b => b.CreatedAt).ToListAsync();
        }

        public async Task<IReadOnlyList<int>> GetOccupiedSeatIdsForScreeningAsync(int screeningId) =>
            await _context.Tickets
                .Where(t => t.Booking.ScreeningId == screeningId
                            && t.Booking.Status != BookingStatus.Cancelled
                            && t.Booking.Status != BookingStatus.Expired)
                .Select(t => t.SeatId)
                .Distinct()
                .ToListAsync();

        public async Task AddAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
        }
    }
}
