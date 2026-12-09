using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Interfaces
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(int movieId, bool asNoTracking = false);
        Task<IReadOnlyList<Movie>> GetAllAsync(bool asNoTracking = true);
        Task<Director?> GetOrCreateDirectorAsync(string fullName);
        Task<IReadOnlyList<CastMember>> GetOrCreateCastAsync(IEnumerable<string> fullNames);
        Task AddAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int movieId);
    }
}
