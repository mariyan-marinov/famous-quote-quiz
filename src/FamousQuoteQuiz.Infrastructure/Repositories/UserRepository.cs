using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly Data.AppDbContext _context;

    public UserRepository(Data.AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.OrderBy(u => u.Username).ToListAsync(cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }

    public void Delete(User user)
    {
        _context.Users.Remove(user);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<PagedResult<User>> GetPagedAsync(PaginatedRequest request, CancellationToken cancellationToken = default)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search;
            query = query.Where(u =>
                u.Username.Contains(search) ||
                u.Email.Contains(search));
        }

        query = (request.SortBy?.ToLowerInvariant()) switch
        {
            "username" => request.SortDir == "asc"
                ? query.OrderBy(u => u.Username)
                : query.OrderByDescending(u => u.Username),
            "email" => request.SortDir == "asc"
                ? query.OrderBy(u => u.Email)
                : query.OrderByDescending(u => u.Email),
            "isactive" => request.SortDir == "asc"
                ? query.OrderBy(u => u.IsActive)
                : query.OrderByDescending(u => u.IsActive),
            _ => request.SortDir == "asc"
                ? query.OrderBy(u => u.CreatedAt)
                : query.OrderByDescending(u => u.CreatedAt),
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<User>
        {
            Items = items,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
