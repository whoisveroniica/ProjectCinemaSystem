using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Movie : BaseEntity
    {
        public int MovieId { get; set; }
        public int DirectorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int RuntimeMinutes { get; set; }
        public DateOnly ReleaseDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CriticScore { get; set; }
        public string AgeRating { get; set; } = string.Empty;
        public MovieGenre Genre { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public string TrailerUrl { get; set; } = string.Empty;

        // Agregacja / Asocjacja
        public Director Director { get; set; } = null!;
        public ICollection<CastMember> Cast { get; set; } = new List<CastMember>();
        public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
    }
}
