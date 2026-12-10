using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record GroupedCinemaScreeningStatsDto(
    string CinemaName,
    int ScreeningsCount,
    decimal AverageBasePrice);
}
