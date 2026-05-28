using FamousQuoteQuiz.Application.DTOs;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FamousQuoteQuiz.Api.Controllers;

/// <summary>
/// User management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]

public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    private bool IsAdmin()
    {
        var roleHeader = Request.Headers["X-User-Role"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(roleHeader))
            return false;
        return Enum.TryParse<FamousQuoteQuiz.Domain.Enums.UserRole>(roleHeader, true, out var role) && role == FamousQuoteQuiz.Domain.Enums.UserRole.Admin;
    }

    /// <summary>
    /// Get all users with pagination, filtering, and sorting.
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "List users", Description = "Returns paginated list of users with optional search, sort, and filter.")]
    [SwaggerResponse(200, "Paginated list of users", typeof(PagedResult<UserDto>))]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll([FromQuery] PaginatedRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllAsync(request, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a user by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [SwaggerOperation(Summary = "Get user by ID")]
    [SwaggerResponse(200, "User found", typeof(UserDto))]
    [SwaggerResponse(404, "User not found")]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var user = await _userService.GetByIdAsync(id, cancellationToken);
        return Ok(user);
    }

    /// <summary>
    /// Create a new user.
    /// </summary>
    [HttpPost]
    [SwaggerOperation(Summary = "Create a new user", Description = "Requires Idempotency-Key header for safe retries.")]
    [SwaggerResponse(201, "User created", typeof(UserDto))]
    [SwaggerResponse(400, "Validation error")]
    [SwaggerResponse(409, "Username or email already exists")]
    public async Task<ActionResult<UserDto>> Create(
        [FromBody] CreateUserRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return BadRequest(new { error = "Idempotency-Key header is required." });

        var user = await _userService.CreateAsync(request, idempotencyKey, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    /// <summary>
    /// Update an existing user.
    /// </summary>
    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Update user")]
    [SwaggerResponse(200, "User updated", typeof(UserDto))]
    [SwaggerResponse(400, "Validation error")]
    [SwaggerResponse(404, "User not found")]
    [SwaggerResponse(409, "Username or email already exists")]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        var user = await _userService.UpdateAsync(id, request, cancellationToken);
        return Ok(user);
    }

    /// <summary>
    /// Disable a user (soft delete).
    /// </summary>
    [HttpPatch("{id:guid}/disable")]
    [SwaggerOperation(Summary = "Disable user", Description = "Sets IsActive to false.")]
    [SwaggerResponse(204, "User disabled")]
    [SwaggerResponse(404, "User not found")]
    public async Task<IActionResult> Disable(Guid id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        await _userService.DisableAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Delete a user permanently.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Delete user permanently")]
    [SwaggerResponse(204, "User deleted")]
    [SwaggerResponse(404, "User not found")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
            return Forbid();
        await _userService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    // Future extension: JWT authentication would protect these endpoints via [Authorize] attribute.
    // Future extension: Caching could be applied to GetAll/GetById with [ResponseCache] or IMemoryCache.
}
