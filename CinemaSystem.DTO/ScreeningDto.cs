using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record ScreeningDto(
    int ScreeningId,
    int MovieId,
    string MovieTitle,
    int HallId,
    string HallName,
    string CinemaName,
    DateTime StartTime,
    ScreeningFormat Format,
    AudioLanguageType AudioType,
    decimal BasePrice);
}
