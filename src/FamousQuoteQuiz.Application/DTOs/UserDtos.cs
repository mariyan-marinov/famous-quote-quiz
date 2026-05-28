using System.ComponentModel.DataAnnotations;

namespace FamousQuoteQuiz.Application.DTOs;

using FamousQuoteQuiz.Domain.Enums;

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}

public class CreateUserRequest
{
    /// <example>john_doe</example>
    [Required(ErrorMessage = "Username is required.")]
    [MaxLength(100, ErrorMessage = "Username cannot exceed 100 characters.")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters.")]
    public string Username { get; set; } = string.Empty;

    /// <example>john@example.com</example>
    [Required(ErrorMessage = "Email is required.")]
    [MaxLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    /// <example>admin</example>
    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <example>User</example>
    public UserRole Role { get; set; } = UserRole.User;
}

public class UpdateUserRequest
{
    /// <example>john_updated</example>
    [MaxLength(100, ErrorMessage = "Username cannot exceed 100 characters.")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters.")]
    public string? Username { get; set; }

    /// <example>john.new@example.com</example>
    [MaxLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string? Email { get; set; }

    /// <example>true</example>
    public bool? IsActive { get; set; }

    /// <example>User</example>
    public UserRole? Role { get; set; }
}
