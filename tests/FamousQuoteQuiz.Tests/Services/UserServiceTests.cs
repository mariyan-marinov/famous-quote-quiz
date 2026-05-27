using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Exceptions;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Application.Services;
using FamousQuoteQuiz.Domain.Common;
using FamousQuoteQuiz.Domain.Entities;
using FamousQuoteQuiz.Domain.Interfaces;

namespace FamousQuoteQuiz.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IIdempotencyService> _idempotencyService = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(
            _userRepo.Object,
            _unitOfWork.Object,
            _idempotencyService.Object,
            NullLogger<UserService>.Instance);
    }

    #region GetByIdAsync

    [Fact]
    public async Task GetById_ExistingUser_ReturnsDto()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _userRepo.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await _sut.GetByIdAsync(user.Id, CancellationToken.None);

        result.Id.Should().Be(user.Id);
        result.Username.Should().Be("testuser");
        result.Email.Should().Be("test@example.com");
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetById_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.GetByIdAsync(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region GetAllAsync

    [Fact]
    public async Task GetAll_WithSearch_FiltersResults()
    {
        var users = new List<User>
        {
            new() { Id = Guid.NewGuid(), Username = "alice", Email = "alice@test.com", IsActive = true, CreatedAt = DateTime.UtcNow },
        };

        _userRepo.Setup(r => r.GetPagedAsync(It.IsAny<PaginatedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<User>
            {
                Items = users,
                Page = 1,
                PageSize = 10,
                TotalCount = 1
            });

        var request = new PaginatedRequest { Search = "ali", Page = 1, PageSize = 10 };
        var result = await _sut.GetAllAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(1);
        result.Items[0].Username.Should().Be("alice");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetAll_WithPagination_ReturnsCorrectPage()
    {
        var users = Enumerable.Range(11, 10).Select(i => new User
        {
            Id = Guid.NewGuid(),
            Username = $"user{i:D2}",
            Email = $"user{i}@test.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddMinutes(-i)
        }).ToList();

        _userRepo.Setup(r => r.GetPagedAsync(It.IsAny<PaginatedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<User>
            {
                Items = users,
                Page = 2,
                PageSize = 10,
                TotalCount = 25
            });

        var request = new PaginatedRequest { Page = 2, PageSize = 10, SortDir = "asc" };
        var result = await _sut.GetAllAsync(request, CancellationToken.None);

        result.Items.Should().HaveCount(10);
        result.Page.Should().Be(2);
        result.TotalCount.Should().Be(25);
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task Create_ValidRequest_CreatesUser()
    {
        var request = new CreateUserRequest { Username = "newuser", Email = "new@example.com" };

        _idempotencyService.Setup(s => s.GetResultAsync<UserDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);
        _userRepo.Setup(r => r.GetByUsernameAsync("newuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _userRepo.Setup(r => r.GetByEmailAsync("new@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.CreateAsync(request, "create-key", CancellationToken.None);

        result.Username.Should().Be("newuser");
        result.Email.Should().Be("new@example.com");
        result.IsActive.Should().BeTrue();
        _userRepo.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_DuplicateUsername_ThrowsConflictException()
    {
        var request = new CreateUserRequest { Username = "taken", Email = "new@example.com" };

        _idempotencyService.Setup(s => s.GetResultAsync<UserDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);
        _userRepo.Setup(r => r.GetByUsernameAsync("taken", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = Guid.NewGuid(), Username = "taken" });

        var act = () => _sut.CreateAsync(request, "key", CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Create_DuplicateEmail_ThrowsConflictException()
    {
        var request = new CreateUserRequest { Username = "newuser", Email = "taken@example.com" };

        _idempotencyService.Setup(s => s.GetResultAsync<UserDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserDto?)null);
        _userRepo.Setup(r => r.GetByUsernameAsync("newuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _userRepo.Setup(r => r.GetByEmailAsync("taken@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = Guid.NewGuid(), Email = "taken@example.com" });

        var act = () => _sut.CreateAsync(request, "key", CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Create_Idempotent_ReturnsCached()
    {
        var cached = new UserDto { Id = Guid.NewGuid(), Username = "cached", Email = "c@c.com", IsActive = true };
        _idempotencyService.Setup(s => s.GetResultAsync<UserDto>("dup-key", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        var request = new CreateUserRequest { Username = "whatever", Email = "w@w.com" };
        var result = await _sut.CreateAsync(request, "dup-key", CancellationToken.None);

        result.Should().BeSameAs(cached);
        _userRepo.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    [Fact]
    public async Task Update_ValidRequest_UpdatesUser()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "old", Email = "old@test.com", IsActive = true, UpdatedAt = DateTime.UtcNow };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _userRepo.Setup(r => r.GetByUsernameAsync("newname", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var request = new UpdateUserRequest { Username = "newname" };
        var result = await _sut.UpdateAsync(userId, request, CancellationToken.None);

        result.Username.Should().Be("newname");
        _userRepo.Verify(r => r.Update(user), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.UpdateAsync(id, new UpdateUserRequest { Username = "x" }, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Update_DuplicateUsername_ThrowsConflictException()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "original", Email = "e@e.com", IsActive = true };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _userRepo.Setup(r => r.GetByUsernameAsync("taken", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = Guid.NewGuid(), Username = "taken" });

        var act = () => _sut.UpdateAsync(userId, new UpdateUserRequest { Username = "taken" }, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    #endregion

    #region DisableAsync

    [Fact]
    public async Task Disable_ExistingUser_SetsInactive()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "u", Email = "u@u.com", IsActive = true };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await _sut.DisableAsync(userId, CancellationToken.None);

        user.IsActive.Should().BeFalse();
        _userRepo.Verify(r => r.Update(user), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Disable_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.DisableAsync(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    #region DeleteAsync

    [Fact]
    public async Task Delete_ExistingUser_Deletes()
    {
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Username = "u", Email = "u@u.com", IsActive = true };

        _userRepo.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await _sut.DeleteAsync(userId, CancellationToken.None);

        _userRepo.Verify(r => r.Delete(user), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistent_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _userRepo.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.DeleteAsync(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion
}
