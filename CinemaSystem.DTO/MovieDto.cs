using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record MovieDto(
    int MovieId,
    string Title,
    int RuntimeMinutes,
    DateOnly ReleaseDate,
    decimal CriticScore,
    string AgeRating,
    MovieGenre Genre,
    string DirectorName,
    IReadOnlyList<string> CastNames);
}
