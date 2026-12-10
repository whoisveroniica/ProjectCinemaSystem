using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record SimpleStatisticsDto(
    int TotalMovies,
    int TotalScreenings,
    int ActiveBookingsCount,
    decimal AverageCriticScore,
    decimal AverageScreeningPrice);
}
