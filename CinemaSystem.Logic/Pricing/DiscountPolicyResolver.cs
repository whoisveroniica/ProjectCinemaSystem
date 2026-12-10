using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaSystem.Logic.Pricing
{
    public sealed class DiscountPolicyResolver
    {
        private readonly IReadOnlyDictionary<TicketType, ITicketDiscountStrategy> _strategies;

        public DiscountPolicyResolver(IEnumerable<ITicketDiscountStrategy> strategies)
        {
            _strategies = strategies.ToDictionary(s => s.TicketType);
        }

        public decimal CalculateTicketPrice(decimal basePrice, TicketType ticketType)
        {
            if (!_strategies.TryGetValue(ticketType, out var strategy))
                throw new InvalidOperationException($"Missing strategy for {ticketType}");

            return strategy.ApplyDiscount(basePrice);
        }
    }
}
