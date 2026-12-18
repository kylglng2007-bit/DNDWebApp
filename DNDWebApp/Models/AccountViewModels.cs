using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models;

public sealed class RegisterViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength( UserNameMaxLength, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "Use letters, numbers, periods, underscores, or hyphens.")]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    private const int UserNameMaxLength = 50;

    [Required]
    [DataType(DataType.Password)]
    [MinLength(8, ErrorMessage = "Use at least 8 characters.")]
    [RegularExpression(@"^(?=.*[^a-zA-Z0-9\s]).+$", ErrorMessage = "Use at least one special character.")]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[^a-zA-Z0-9\s]).+$", ErrorMessage = "Use at least one special character.")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class LoginViewModel
{
    [Required]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public sealed class StoryDashboardViewModel
{
    public bool HasSavedProgress { get; set; }
    public string? CurrentNodeTitle { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
