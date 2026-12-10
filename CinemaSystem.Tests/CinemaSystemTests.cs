namespace CinemaSystem.Tests;

using CinemaSystem.DAL;
using CinemaSystem.DAL.Repositories;
using CinemaSystem.Logic.Pricing;
using CinemaSystem.Logic.Services;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using Xunit;

public sealed class CinemaSystemTests
{
    private static CinemaDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<CinemaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new CinemaDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    private static DiscountPolicyResolver CreateResolver() =>
        new(new ITicketDiscountStrategy[]
        {
            new StandardTicketPolicy(),
            new StudentTicketPolicy(),
            new SeniorTicketPolicy(),
            new ChildrenTicketPolicy()
        });

    [Fact]
    public void StudentDiscountPolicy_ShouldApply30PercentDiscount()
    {
        var resolver = CreateResolver();
        var price = resolver.CalculateTicketPrice(40.00m, TicketType.Student);
        Assert.Equal(28.00m, price);
    }

    [Fact]
    public async Task UserBookingService_BookAndCancelTicket_ShouldPreventDoubleBookingAfterBooking()
    {
        await using var context = CreateInMemoryContext();
        var movieRepo = new EfMovieRepository(context);
        var screeningRepo = new EfScreeningRepository(context);
        var bookingRepo = new EfBookingRepository(context);
        var service = new UserBookingService(movieRepo, screeningRepo, bookingRepo, CreateResolver());

        // Seans #1 ma salę #1 z miejscami 1 (A1), 2 (A2), 3 (A3)
        var created = await service.BookTicketAsync(1, 1, TicketType.Student, "jan@test.pl");
        Assert.Equal(21.00m, created.TotalAmount);

        // Ponowna rezerwacja tego samego miejsca na ten sam seans musi rzucić wyjątek
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.BookTicketAsync(1, 1, TicketType.Standard, "anna@test.pl"));

        // Po anulowaniu miejsce powinno być znów dostępne
        await service.CancelTicketAsync(created.BookingId);
        var availableSeats = await service.GetAvailableSeatsAsync(1);
        Assert.Contains(availableSeats, s => s.SeatId == 1);
    }

    [Fact]
    public async Task CinemaStatisticsService_ShouldReturnSimpleAndGroupedStats()
    {
        await using var context = CreateInMemoryContext();
        var stats = new CinemaStatisticsService(context);

        var simple = await stats.GetSimpleStatisticsAsync();
        Assert.Equal(2, simple.TotalMovies);
        Assert.Equal(2, simple.TotalScreenings);

        var groupedByGenre = await stats.GetStatsGroupedByGenreAsync();
        Assert.Contains(groupedByGenre, g => g.Genre == MovieGenre.SciFi && g.ScreeningsCount == 2);
    }
}