using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Exceptions;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace FamousQuoteQuiz.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IIdempotencyService idempotencyService,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _idempotencyService = idempotencyService;
        _logger = logger;
    }

    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        return MapToDto(user);
    }

    public async Task<PagedResult<UserDto>> GetAllAsync(PaginatedRequest request, CancellationToken cancellationToken = default)
    {
        var pagedUsers = await _userRepository.GetPagedAsync(request, cancellationToken);

        return new PagedResult<UserDto>
        {
            Items = pagedUsers.Items.Select(MapToDto).ToList(),
            Page = pagedUsers.Page,
            PageSize = pagedUsers.PageSize,
            TotalCount = pagedUsers.TotalCount
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        // Idempotency check
        var existing = await _idempotencyService.GetResultAsync<UserDto>(idempotencyKey, cancellationToken);
        if (existing is not null)
        {
            _logger.LogInformation("Idempotent request detected for key {Key}, returning cached result", idempotencyKey);
            return existing;
        }

        // Validate uniqueness
        var existingByUsername = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existingByUsername is not null)
            throw new ConflictException($"Username '{request.Username}' is already taken.");

        var existingByEmail = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingByEmail is not null)
            throw new ConflictException($"Email '{request.Email}' is already in use.");

        var now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
            CreatedBy = request.CreatedBy,
            Role = request.Role
        };

        await _userRepository.AddAsync(user, cancellationToken);

        var dto = MapToDto(user);
        await _idempotencyService.SaveResultAsync(idempotencyKey, dto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created user {UserId} with username {Username}", user.Id, user.Username);
        return dto;
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        if (request.Username is not null && request.Username != user.Username)
        {
            var existingByUsername = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
            if (existingByUsername is not null)
                throw new ConflictException($"Username '{request.Username}' is already taken.");
            user.Username = request.Username;
        }

        if (request.Email is not null && request.Email != user.Email)
        {
            var existingByEmail = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingByEmail is not null)
                throw new ConflictException($"Email '{request.Email}' is already in use.");
            user.Email = request.Email;
        }

        if (request.IsActive.HasValue)
        {
            user.IsActive = request.IsActive.Value;
        }

        user.UpdatedAt = DateTime.UtcNow;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated user {UserId}", user.Id);
        return MapToDto(user);
    }

    public async Task DisableAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Disabled user {UserId}", user.Id);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(User), id);

        _userRepository.Delete(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted user {UserId}", user.Id);
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt,
        CreatedBy = user.CreatedBy,
        Role = user.Role
    };
}
