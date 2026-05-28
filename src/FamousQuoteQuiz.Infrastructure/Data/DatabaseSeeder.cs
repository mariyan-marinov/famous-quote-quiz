using FamousQuoteQuiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FamousQuoteQuiz.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        if (await context.Quotes.AnyAsync())
        {
            logger.LogInformation("Database already seeded, skipping");
            return;
        }

        var now = DateTime.UtcNow;
        var quotes = new List<Quote>
        {
            new() { Id = Guid.NewGuid(), Text = "The only thing we have to fear is fear itself.", Author = "Franklin D. Roosevelt", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "I think, therefore I am.", Author = "René Descartes", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "To be or not to be, that is the question.", Author = "William Shakespeare", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "In the middle of difficulty lies opportunity.", Author = "Albert Einstein", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "That which does not kill us makes us stronger.", Author = "Friedrich Nietzsche", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "The unexamined life is not worth living.", Author = "Socrates", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "I have a dream that one day this nation will rise up.", Author = "Martin Luther King Jr.", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "The only way to do great work is to love what you do.", Author = "Steve Jobs", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "Be the change that you wish to see in the world.", Author = "Mahatma Gandhi", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "Give me liberty, or give me death!", Author = "Patrick Henry", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "Knowledge is power.", Author = "Francis Bacon", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "Life is what happens when you're busy making other plans.", Author = "John Lennon", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "The greatest glory in living lies not in never falling, but in rising every time we fall.", Author = "Nelson Mandela", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "It is during our darkest moments that we must focus to see the light.", Author = "Aristotle", CreatedAt = now, UpdatedAt = now },
            new() { Id = Guid.NewGuid(), Text = "Whoever is happy will make others happy too.", Author = "Anne Frank", CreatedAt = now, UpdatedAt = now },
        };

        await context.Quotes.AddRangeAsync(quotes);


        // Seed an admin user
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@example.com",
            IsActive = true,
            Role = FamousQuoteQuiz.Domain.Enums.UserRole.Admin,
            CreatedAt = now,
            UpdatedAt = now
        };
        await context.Users.AddAsync(adminUser);

        // Seed a default user for testing
        var defaultUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "demo_user",
            Email = "demo@example.com",
            IsActive = true,
            Role = FamousQuoteQuiz.Domain.Enums.UserRole.User,
            CreatedAt = now,
            UpdatedAt = now
        };
        await context.Users.AddAsync(defaultUser);

        await context.SaveChangesAsync();
        logger.LogInformation("Database seeded with {Count} quotes and a demo user", quotes.Count);
    }
}
