using System;
using System.Collections.Generic;
using System.Text;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;

namespace CinemaSystem.Logic.Pricing
{
    public abstract class TicketDiscountPolicy : ITicketDiscountStrategy
    {
        public abstract TicketType TicketType { get; }
        protected abstract decimal DiscountRate { get; } // np. 0.30m oznacza 30% zniżki

        public virtual decimal ApplyDiscount(decimal basePrice)
        {
            if (basePrice < 0)
                throw new ArgumentOutOfRangeException(nameof(basePrice));

            return Math.Round(basePrice * (1m - DiscountRate), 2);
        }
    }

    public sealed class StandardTicketPolicy : TicketDiscountPolicy
    {
        public override TicketType TicketType => TicketType.Standard;
        protected override decimal DiscountRate => 0.00m;
    }

    public sealed class StudentTicketPolicy : TicketDiscountPolicy
    {
        public override TicketType TicketType => TicketType.Student;
        protected override decimal DiscountRate => 0.30m;
    }

    public sealed class SeniorTicketPolicy : TicketDiscountPolicy
    {
        public override TicketType TicketType => TicketType.Senior;
        protected override decimal DiscountRate => 0.25m;
    }

    public sealed class ChildrenTicketPolicy : TicketDiscountPolicy
    {
        public override TicketType TicketType => TicketType.Children;
        protected override decimal DiscountRate => 0.50m;
    }
}
