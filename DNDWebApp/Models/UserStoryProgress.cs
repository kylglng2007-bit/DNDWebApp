using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models;

public sealed class UserStoryProgress
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string CurrentNodeId { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
