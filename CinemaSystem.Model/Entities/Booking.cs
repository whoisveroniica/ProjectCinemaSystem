using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Abstractions;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Entities
{
    public sealed class Booking : BaseEntity
    {
        public int BookingId { get; set; }
        public int ScreeningId { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public BookingStatus Status { get; set; }

        public Screening Screening { get; set; } = null!;

        // Kompozycja: rezerwacja posiada bilety
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        public void Cancel()
        {
            if (Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Booking is already cancelled.");

            Status = BookingStatus.Cancelled;
        }
    }
}
