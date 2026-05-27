using FamousQuoteQuiz.Application.DTOs;

namespace FamousQuoteQuiz.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<UserDto>> GetAllAsync(PaginatedRequest request, CancellationToken cancellationToken = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default);
    Task DisableAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
