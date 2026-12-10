using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaSystem.DAL.Repositories
{
    public sealed class EfScreeningRepository : IScreeningRepository
    {
        private readonly CinemaDbContext _context;

        public EfScreeningRepository(CinemaDbContext context) => _context = context;

        public async Task<Screening?> GetByIdAsync(int screeningId, bool asNoTracking = false)
        {
            var query = _context.Screenings
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(s => s.ScreeningId == screeningId);
        }

        public async Task<IReadOnlyList<Screening>> GetAllAsync(bool asNoTracking = true)
        {
            var query = _context.Screenings
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.OrderBy(s => s.StartTime).ToListAsync();
        }

        public async Task<IReadOnlyList<Screening>> GetByMovieIdAsync(int movieId, bool asNoTracking = true)
        {
            var query = _context.Screenings
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .Where(s => s.MovieId == movieId);

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.OrderBy(s => s.StartTime).ToListAsync();
        }

        public async Task<Hall?> GetHallWithSeatsAsync(int hallId) =>
            await _context.Halls
                .Include(h => h.Seats)
                .Include(h => h.Cinema)
                .FirstOrDefaultAsync(h => h.HallId == hallId);

        public async Task AddAsync(Screening screening)
        {
            _context.Screenings.Add(screening);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Screening screening)
        {
            _context.Screenings.Update(screening);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int screeningId)
        {
            var screening = await _context.Screenings.FindAsync(screeningId);
            if (screening is not null)
            {
                _context.Screenings.Remove(screening);
                await _context.SaveChangesAsync();
            }
        }
    }
}
