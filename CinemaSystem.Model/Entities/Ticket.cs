using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Ticket : BaseEntity
    {
        public int TicketId { get; set; }
        public int BookingId { get; set; }
        public int SeatId { get; set; }
        public TicketType Type { get; set; }
        public decimal FinalPrice { get; set; }

        public Booking Booking { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
    }
}
