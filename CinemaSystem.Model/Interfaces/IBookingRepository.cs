using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(int bookingId, bool asNoTracking = false);
        Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(bool asNoTracking = true);
        Task<IReadOnlyList<int>> GetOccupiedSeatIdsForScreeningAsync(int screeningId);
        Task AddAsync(Booking booking);
        Task UpdateAsync(Booking booking);
    }
}
