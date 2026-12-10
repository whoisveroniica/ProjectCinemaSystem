using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using CinemaSystem.DAL;
using CinemaSystem.DAL.Repositories;
using CinemaSystem.Logic.Pricing;
using CinemaSystem.Logic.Services;
using CinemaSystem.Model.Enums;
using CinemaSystem.Model.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

    var services = new ServiceCollection();

    services.AddDbContext<CinemaDbContext>(options =>
    options.UseSqlite("Data Source=cinema_system.db"));

services.AddScoped<IMovieRepository, EfMovieRepository>();
services.AddScoped<IScreeningRepository, EfScreeningRepository>();
services.AddScoped<IBookingRepository, EfBookingRepository>();

services.AddSingleton<ITicketDiscountStrategy, StandardTicketPolicy>();
services.AddSingleton<ITicketDiscountStrategy, StudentTicketPolicy>();
services.AddSingleton<ITicketDiscountStrategy, SeniorTicketPolicy>();
services.AddSingleton<ITicketDiscountStrategy, ChildrenTicketPolicy>();
services.AddSingleton<DiscountPolicyResolver>();

services.AddScoped<AdminCinemaService>();
services.AddScoped<UserBookingService>();
services.AddScoped<CinemaStatisticsService>();

using var provider = services.BuildServiceProvider();

using (var scope = provider.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
    await db.Database.EnsureCreatedAsync();
}

while (true)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("       CINEMA CHAIN MANAGEMENT SYSTEM");
    Console.WriteLine("========================================");
    Console.WriteLine("1. Role: ADMIN");
    Console.WriteLine("2. Role: USER");
    Console.WriteLine("3. Show LINQ Statistics (Simple & Grouped)");
    Console.WriteLine("0. Exit");
    Console.Write("Select option: ");

    var roleChoice = Console.ReadLine()?.Trim();
    if (roleChoice == "0") break;

    using var scope = provider.CreateScope();
    var adminService = scope.ServiceProvider.GetRequiredService<AdminCinemaService>();
    var userService = scope.ServiceProvider.GetRequiredService<UserBookingService>();
    var statsService = scope.ServiceProvider.GetRequiredService<CinemaStatisticsService>();

    try
    {
        if (roleChoice == "1")
        {
            await RunAdminMenuAsync(adminService);
        }
        else if (roleChoice == "2")
        {
            await RunUserMenuAsync(userService);
        }
        else if (roleChoice == "3")
        {
            await ShowStatisticsAsync(statsService);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] {ex.Message}");
    }
}

static async Task RunAdminMenuAsync(AdminCinemaService admin)
{
    while (true)
    {
        Console.WriteLine("\n--- ADMIN MENU ---");
        Console.WriteLine("1. Add movie");
        Console.WriteLine("2. Show movies");
        Console.WriteLine("3. Update movie");
        Console.WriteLine("4. Delete movie");
        Console.WriteLine("5. Add screening");
        Console.WriteLine("6. Show screenings");
        Console.WriteLine("7. Update screening");
        Console.WriteLine("8. Delete screening");
        Console.WriteLine("9. Show current bookings");
        Console.WriteLine("0. Back to role selection");
        Console.Write("Choice: ");

        var op = Console.ReadLine()?.Trim();
        if (op == "0") break;

        switch (op)
        {
            case "1":
                Console.Write("Title: ");
                var title = Console.ReadLine()!;
                Console.Write("Runtime (minutes): ");
                var runtime = int.Parse(Console.ReadLine()!);
                Console.Write("Release date (YYYY-MM-DD): ");
                var relDate = DateOnly.Parse(Console.ReadLine()!);
                Console.Write("Description: ");
                var desc = Console.ReadLine()!;
                Console.Write("Critic score (0-10): ");
                var score = decimal.Parse(Console.ReadLine()!);
                Console.Write("Age rating (e.g. PG-13): ");
                var rating = Console.ReadLine()!;
                Console.WriteLine("Genres: " + string.Join(", ", Enum.GetNames<MovieGenre>()));
                var genre = Enum.Parse<MovieGenre>(Console.ReadLine()!, ignoreCase: true);
                Console.Write("Director full name: ");
                var director = Console.ReadLine()!;
                Console.Write("Cast names (comma separated): ");
                var cast = Console.ReadLine()!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                var added = await admin.AddMovieAsync(title, runtime, relDate, desc, score, rating, genre, director, cast);
                Console.WriteLine($"Added movie #{added.MovieId}: {added.Title} ({added.Genre})");
                break;

            case "2":
                var movies = await admin.GetAllMoviesAsync();
                foreach (var m in movies)
                    Console.WriteLine($"#{m.MovieId} | {m.Title} | {m.Genre} | {m.RuntimeMinutes} min | Score: {m.CriticScore} | Dir: {m.DirectorName} | Cast: {string.Join(", ", m.CastNames)}");
                break;

            case "3":
                Console.Write("Movie ID to update: ");
                var updMovieId = int.Parse(Console.ReadLine()!);
                Console.Write("New title: ");
                var updTitle = Console.ReadLine()!;
                Console.Write("New runtime (minutes): ");
                var updRuntime = int.Parse(Console.ReadLine()!);
                Console.Write("New critic score: ");
                var updScore = decimal.Parse(Console.ReadLine()!);
                Console.WriteLine("Genres: " + string.Join(", ", Enum.GetNames<MovieGenre>()));
                var updGenre = Enum.Parse<MovieGenre>(Console.ReadLine()!, ignoreCase: true);

                await admin.UpdateMovieAsync(updMovieId, updTitle, updRuntime, updScore, updGenre);
                Console.WriteLine("Movie updated.");
                break;

            case "4":
                Console.Write("Movie ID to delete: ");
                var delMovieId = int.Parse(Console.ReadLine()!);
                await admin.DeleteMovieAsync(delMovieId);
                Console.WriteLine("Movie deleted.");
                break;

            case "5":
                Console.Write("Movie ID: ");
                var scrMovieId = int.Parse(Console.ReadLine()!);
                Console.Write("Hall ID: ");
                var hallId = int.Parse(Console.ReadLine()!);
                Console.Write("Start time (YYYY-MM-DD HH:mm): ");
                var startTime = DateTime.Parse(Console.ReadLine()!);
                Console.WriteLine("Formats: " + string.Join(", ", Enum.GetNames<ScreeningFormat>()));
                var format = Enum.Parse<ScreeningFormat>(Console.ReadLine()!, ignoreCase: true);
                Console.WriteLine("Audio types: " + string.Join(", ", Enum.GetNames<AudioLanguageType>()));
                var audio = Enum.Parse<AudioLanguageType>(Console.ReadLine()!, ignoreCase: true);
                Console.Write("Base price: ");
                var price = decimal.Parse(Console.ReadLine()!);

                var createdScr = await admin.AddScreeningAsync(scrMovieId, hallId, startTime, format, audio, price);
                Console.WriteLine($"Added screening #{createdScr.ScreeningId} for '{createdScr.MovieTitle}' at {createdScr.StartTime:yyyy-MM-dd HH:mm}");
                break;

            case "6":
                var screenings = await admin.GetAllScreeningsAsync();
                foreach (var s in screenings)
                    Console.WriteLine($"#{s.ScreeningId} | {s.CinemaName} - {s.HallName} | {s.MovieTitle} | {s.StartTime:yyyy-MM-dd HH:mm} | {s.Format}/{s.AudioType} | {s.BasePrice:F2} PLN");
                break;

            case "7":
                Console.Write("Screening ID to update: ");
                var updScrId = int.Parse(Console.ReadLine()!);
                Console.Write("New start time (YYYY-MM-DD HH:mm): ");
                var updStart = DateTime.Parse(Console.ReadLine()!);
                Console.WriteLine("Formats: " + string.Join(", ", Enum.GetNames<ScreeningFormat>()));
                var updFormat = Enum.Parse<ScreeningFormat>(Console.ReadLine()!, ignoreCase: true);
                Console.WriteLine("Audio types: " + string.Join(", ", Enum.GetNames<AudioLanguageType>()));
                var updAudio = Enum.Parse<AudioLanguageType>(Console.ReadLine()!, ignoreCase: true);
                Console.Write("New base price: ");
                var updPrice = decimal.Parse(Console.ReadLine()!);

                await admin.UpdateScreeningAsync(updScrId, updStart, updFormat, updAudio, updPrice);
                Console.WriteLine("Screening updated.");
                break;

            case "8":
                Console.Write("Screening ID to delete: ");
                var delScrId = int.Parse(Console.ReadLine()!);
                await admin.DeleteScreeningAsync(delScrId);
                Console.WriteLine("Screening deleted.");
                break;

            case "9":
                var bookings = await admin.GetCurrentBookingsAsync();
                foreach (var b in bookings)
                    Console.WriteLine($"Booking #{b.BookingId} | {b.Status} | {b.CustomerEmail} | {b.MovieTitle} ({b.CinemaName}, {b.HallName}) | Seats: {string.Join(", ", b.SeatLocations)} | Total: {b.TotalAmount:F2} PLN");
                break;
        }
    }
}

static async Task RunUserMenuAsync(UserBookingService user)
{
    while (true)
    {
        Console.WriteLine("\n--- USER MENU ---");
        Console.WriteLine("1. View available movies");
        Console.WriteLine("2. View screenings of a movie");
        Console.WriteLine("3. Book ticket");
        Console.WriteLine("4. Cancel ticket");
        Console.WriteLine("0. Back to role selection");
        Console.Write("Choice: ");

        var op = Console.ReadLine()?.Trim();
        if (op == "0") break;

        switch (op)
        {
            case "1":
                var movies = await user.GetAvailableMoviesAsync();
                foreach (var m in movies)
                    Console.WriteLine($"#{m.MovieId} | {m.Title} ({m.Genre}, {m.RuntimeMinutes} min) | Score: {m.CriticScore}");
                break;

            case "2":
                Console.Write("Enter Movie ID: ");
                var movieId = int.Parse(Console.ReadLine()!);
                var screenings = await user.GetScreeningsForMovieAsync(movieId);
                foreach (var s in screenings)
                    Console.WriteLine($"Screening #{s.ScreeningId} | {s.CinemaName} - {s.HallName} | {s.StartTime:yyyy-MM-dd HH:mm} | {s.Format}/{s.AudioType} | Base: {s.BasePrice:F2} PLN");
                break;

            case "3":
                Console.Write("Enter Screening ID: ");
                var screeningId = int.Parse(Console.ReadLine()!);
                var freeSeats = await user.GetAvailableSeatsAsync(screeningId);
                Console.WriteLine("Free seats: " + string.Join(", ", freeSeats.Select(x => $"[ID:{x.SeatId} {x.SeatLocation} ({x.Type})]")));

                Console.Write("Enter Seat ID: ");
                var seatId = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Ticket types: " + string.Join(", ", Enum.GetNames<TicketType>()));
                var ticketType = Enum.Parse<TicketType>(Console.ReadLine()!, ignoreCase: true);
                Console.Write("Your email: ");
                var email = Console.ReadLine()!;

                var booking = await user.BookTicketAsync(screeningId, seatId, ticketType, email);
                Console.WriteLine($"Booked! Booking ID: #{booking.BookingId}, Seat: {string.Join(", ", booking.SeatLocations)}, Price: {booking.TotalAmount:F2} PLN");
                break;

            case "4":
                Console.Write("Enter Booking ID to cancel: ");
                var bookingId = int.Parse(Console.ReadLine()!);
                await user.CancelTicketAsync(bookingId);
                Console.WriteLine($"Booking #{bookingId} cancelled.");
                break;
        }
    }
}

static async Task ShowStatisticsAsync(CinemaStatisticsService stats)
{
    var simple = await stats.GetSimpleStatisticsAsync();
    Console.WriteLine("\n--- SIMPLE LINQ STATISTICS ---");
    Console.WriteLine($"Movies: {simple.TotalMovies} | Screenings: {simple.TotalScreenings} | Active bookings: {simple.ActiveBookingsCount} | Avg score: {simple.AverageCriticScore} | Avg price: {simple.AverageScreeningPrice:F2}");

    var byGenre = await stats.GetStatsGroupedByGenreAsync();
    Console.WriteLine("\n--- GROUPED BY GENRE (LINQ GroupBy) ---");
    foreach (var g in byGenre)
        Console.WriteLine($"Genre: {g.Genre} | Screenings: {g.ScreeningsCount} | Active tickets: {g.ActiveTicketsCount} | Revenue: {g.TotalRevenue:F2} PLN");

    var byCinema = await stats.GetStatsGroupedByCinemaAsync();
    Console.WriteLine("\n--- GROUPED BY CINEMA (LINQ GroupBy) ---");
    foreach (var c in byCinema)
        Console.WriteLine($"Cinema: {c.CinemaName} | Screenings: {c.ScreeningsCount} | Avg base price: {c.AverageBasePrice:F2} PLN");
}