using System.ComponentModel.DataAnnotations;

namespace ABEFWebApp.Models;

public class PageView
{
    public int Id { get; set; }

    [Required]
    [MaxLength(500)]
    public string Path { get; set; } = string.Empty;

    [MaxLength(450)]
    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public DateTime VisitedAt { get; set; } = DateTime.UtcNow;
}
