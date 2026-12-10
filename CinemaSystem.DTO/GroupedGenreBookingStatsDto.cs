using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record GroupedGenreBookingStatsDto(
    MovieGenre Genre,
    int ScreeningsCount,
    int ActiveTicketsCount,
    decimal TotalRevenue);
}
