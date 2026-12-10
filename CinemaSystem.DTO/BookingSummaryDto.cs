using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.DTO
{
    public sealed record BookingSummaryDto(
    int BookingId,
    int ScreeningId,
    string MovieTitle,
    string CinemaName,
    string HallName,
    DateTime StartTime,
    string CustomerEmail,
    BookingStatus Status,
    decimal TotalAmount,
    IReadOnlyList<string> SeatLocations);
}
