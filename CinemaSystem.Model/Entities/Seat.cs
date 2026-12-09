using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Seat : BaseEntity
    {
        public int SeatId { get; set; }
        public int HallId { get; set; }
        public string SeatLocation { get; set; } = string.Empty;
        public SeatType Type { get; set; }

        public Hall Hall { get; set; } = null!;
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
