using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Entities;
using CinemaSystem.Model.Enums;

namespace CinemaSystem.Model.Interfaces
{
    public interface ITicketDiscountStrategy
    {
        TicketType TicketType { get; }
        decimal ApplyDiscount(decimal basePrice);
    }
}
