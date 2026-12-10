using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaSystem.DAL.Repositories
{
    public sealed class EfMovieRepository : IMovieRepository
    {
        private readonly CinemaDbContext _context;

        public EfMovieRepository(CinemaDbContext context) => _context = context;

        public async Task<Movie?> GetByIdAsync(int movieId, bool asNoTracking = false)
        {
            var query = _context.Movies
                .Include(m => m.Director)
                .Include(m => m.Cast)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(m => m.MovieId == movieId);
        }

        public async Task<IReadOnlyList<Movie>> GetAllAsync(bool asNoTracking = true)
        {
            var query = _context.Movies
                .Include(m => m.Director)
                .Include(m => m.Cast)
                .AsQueryable();

            if (asNoTracking)
                query = query.AsNoTracking();

            return await query.OrderBy(m => m.Title).ToListAsync();
        }

        public async Task<Director?> GetOrCreateDirectorAsync(string fullName)
        {
            var normalized = fullName.Trim();
            var director = await _context.Directors
                .FirstOrDefaultAsync(d => d.FullName.ToLower() == normalized.ToLower());

            if (director is not null)
                return director;

            director = new Director { FullName = normalized };
            _context.Directors.Add(director);
            await _context.SaveChangesAsync();
            return director;
        }

        public async Task<IReadOnlyList<CastMember>> GetOrCreateCastAsync(IEnumerable<string> fullNames)
        {
            var result = new List<CastMember>();
            foreach (var name in fullNames.Select(n => n.Trim()).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct())
            {
                var actor = await _context.CastMembers
                    .FirstOrDefaultAsync(c => c.FullName.ToLower() == name.ToLower());

                if (actor is null)
                {
                    actor = new CastMember { FullName = name };
                    _context.CastMembers.Add(actor);
                    await _context.SaveChangesAsync();
                }

                result.Add(actor);
            }
            return result;
        }

        public async Task AddAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Movie movie)
        {
            _context.Movies.Update(movie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int movieId)
        {
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie is not null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
        }
    }
}
