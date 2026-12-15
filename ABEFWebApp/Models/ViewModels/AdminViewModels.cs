using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ABEFWebApp.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int UserCount { get; init; }
    public int MemberCount { get; init; }
    public int SubmittedAssessmentCount { get; init; }
    public int ResourceCount { get; init; }
    public int EventCount { get; init; }
    public int UnreadContactCount { get; init; }
}

public class AdminStatisticsViewModel
{
    public int TotalPageViews { get; init; }
    public int PageViewsLast7Days { get; init; }
    public IReadOnlyList<AdminTopPageViewModel> TopPages { get; init; } = [];
    public IReadOnlyList<AdminDailyPageViewViewModel> DailyViews { get; init; } = [];
}

public class AdminTopPageViewModel
{
    public string Path { get; init; } = string.Empty;
    public int Views { get; init; }
}

public class AdminDailyPageViewViewModel
{
    public DateTime Day { get; init; }
    public int Views { get; init; }
}

public class AdminUserListItemViewModel
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Organisation { get; init; }
    public string Role { get; init; } = "Member";
    public bool IsLocked { get; init; }
}

public class AdminUsersPageViewModel
{
    public IReadOnlyList<AdminUserListItemViewModel> Users { get; init; } = [];
    public IReadOnlyList<SelectListItem> RoleOptions { get; init; } = [];
}

public class AdminChangeRoleInput
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "Member";
}

public class AdminLockUserInput
{
    [Required]
    public string UserId { get; set; } = string.Empty;
}

public class AdminResourceListItemViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Section { get; init; } = string.Empty;
    public string ResourceType { get; init; } = string.Empty;
    public bool IsPublished { get; init; }
    public string? FileName { get; init; }
    public DateTime CreatedAt { get; init; }
}

public class AdminResourceFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Section { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ResourceType { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    [MaxLength(300)]
    public string? ExternalUrl { get; set; }

    public bool IsPublished { get; set; } = true;

    public string? ExistingFileName { get; set; }

    public IFormFile? UploadFile { get; set; }

    public IReadOnlyList<SelectListItem> SectionOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> TypeOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> CategoryOptions { get; set; } = [];
}

public class AdminEventListItemViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public string Location { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public bool IsPublished { get; init; }
}

public class AdminEventFormViewModel
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; } = DateTime.Today.AddDays(7).AddHours(10);

    [Required]
    [MaxLength(150)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = "Webinar";

    [Required]
    [MaxLength(500)]
    public string ShortDescription { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? RegisterUrl { get; set; }

    public bool IsPublished { get; set; } = true;

    public IReadOnlyList<SelectListItem> TypeOptions { get; set; } = [];
}

public class AdminContactListItemViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Organisation { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsRead { get; init; }
    public string Preview { get; init; } = string.Empty;
}

public class AdminContactDetailViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Organisation { get; init; }
    public string Message { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public bool IsRead { get; init; }
}
