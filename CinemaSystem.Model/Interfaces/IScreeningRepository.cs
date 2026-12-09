using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Interfaces
{
    public interface IScreeningRepository
    {
        Task<Screening?> GetByIdAsync(int screeningId, bool asNoTracking = false);
        Task<IReadOnlyList<Screening>> GetAllAsync(bool asNoTracking = true);
        Task<IReadOnlyList<Screening>> GetByMovieIdAsync(int movieId, bool asNoTracking = true);
        Task<Hall?> GetHallWithSeatsAsync(int hallId);
        Task AddAsync(Screening screening);
        Task UpdateAsync(Screening screening);
        Task DeleteAsync(int screeningId);
    }
}
