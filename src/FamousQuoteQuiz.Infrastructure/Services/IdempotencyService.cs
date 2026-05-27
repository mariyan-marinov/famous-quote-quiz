using System.Text.Json;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Services;

public class IdempotencyService : IIdempotencyService
{
    private readonly AppDbContext _context;

    public IdempotencyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _context.Set<IdempotencyRecord>()
            .AnyAsync(r => r.Key == key, cancellationToken);
    }

    public async Task<T?> GetResultAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        var record = await _context.Set<IdempotencyRecord>()
            .FirstOrDefaultAsync(r => r.Key == key, cancellationToken);

        if (record is null)
            return null;

        return JsonSerializer.Deserialize<T>(record.ResultJson);
    }

    public async Task SaveResultAsync<T>(string key, T result, CancellationToken cancellationToken = default) where T : class
    {
        var record = new IdempotencyRecord
        {
            Key = key,
            ResultJson = JsonSerializer.Serialize(result),
            CreatedAt = DateTime.UtcNow
        };

        await _context.Set<IdempotencyRecord>().AddAsync(record, cancellationToken);
    }
}
