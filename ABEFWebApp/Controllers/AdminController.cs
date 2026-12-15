using ABEFWebApp.Data;
using ABEFWebApp.Helpers;
using ABEFWebApp.Models;
using ABEFWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ABEFWebApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private static readonly string[] AppRoles = ["Member", "Evaluator", "Admin"];
    private static readonly string[] ResourceTypes = ["PDF", "Video", "Link", "Template"];
    private static readonly string[] ResourceSections =
        Enum.GetValues<ResourceSection>().Select(s => s.ToString()).ToArray();
    private static readonly string[] EventTypes = ["Webinar", "Workshop", "Conference"];
    private const long MaxPdfBytes = 10 * 1024 * 1024;

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IWebHostEnvironment _env;

    public AdminController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.AsNoTracking().ToListAsync();
        var memberCount = 0;
        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, "Member"))
            {
                memberCount++;
            }
        }

        var viewModel = new AdminDashboardViewModel
        {
            UserCount = users.Count,
            MemberCount = memberCount,
            SubmittedAssessmentCount = await _db.Assessments.CountAsync(a => a.Status == "Submitted"),
            ResourceCount = await _db.Resources.CountAsync(),
            EventCount = await _db.Events.CountAsync(),
            UnreadContactCount = await _db.ContactMessages.CountAsync(m => !m.IsRead)
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Statistics()
    {
        var now = DateTime.UtcNow;
        var last7Days = now.AddDays(-7);
        var last14DaysStart = now.Date.AddDays(-13);

        var totalViews = await _db.PageViews.AsNoTracking().CountAsync();
        var viewsLast7Days = await _db.PageViews
            .AsNoTracking()
            .CountAsync(p => p.VisitedAt >= last7Days);

        var topPages = await _db.PageViews
            .AsNoTracking()
            .GroupBy(p => p.Path)
            .Select(g => new AdminTopPageViewModel
            {
                Path = g.Key,
                Views = g.Count()
            })
            .OrderByDescending(x => x.Views)
            .Take(10)
            .ToListAsync();

        var recentVisits = await _db.PageViews
            .AsNoTracking()
            .Where(p => p.VisitedAt >= last14DaysStart)
            .Select(p => p.VisitedAt)
            .ToListAsync();

        var dailyLookup = recentVisits
            .GroupBy(d => d.Date)
            .ToDictionary(g => g.Key, g => g.Count());
        var daily = new List<AdminDailyPageViewViewModel>();
        for (var i = 0; i < 14; i++)
        {
            var day = last14DaysStart.AddDays(i).Date;
            daily.Add(new AdminDailyPageViewViewModel
            {
                Day = day,
                Views = dailyLookup.TryGetValue(day, out var count) ? count : 0
            });
        }

        return View(new AdminStatisticsViewModel
        {
            TotalPageViews = totalViews,
            PageViewsLast7Days = viewsLast7Days,
            TopPages = topPages,
            DailyViews = daily
        });
    }

    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();

        var items = new List<AdminUserListItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var role = AppRoles.FirstOrDefault(r => roles.Contains(r)) ?? roles.FirstOrDefault() ?? "Member";
            items.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                Organisation = user.Organisation,
                Role = role,
                IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow
            });
        }

        return View(new AdminUsersPageViewModel
        {
            Users = items,
            RoleOptions = AppRoles.Select(r => new SelectListItem(r, r)).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(AdminChangeRoleInput input)
    {
        if (!AppRoles.Contains(input.Role))
        {
            TempData["Error"] = "Invalid role.";
            return RedirectToAction(nameof(Users));
        }

        var user = await _userManager.FindByIdAsync(input.UserId);
        if (user is null)
        {
            return NotFound();
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is not null
            && string.Equals(currentUser.Id, user.Id, StringComparison.Ordinal)
            && !string.Equals(input.Role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            TempData["Error"] = "You cannot remove your own Admin role.";
            return RedirectToAction(nameof(Users));
        }

        var existingRoles = await _userManager.GetRolesAsync(user);
        var toRemove = existingRoles.Where(r => AppRoles.Contains(r)).ToList();
        if (toRemove.Count > 0)
        {
            await _userManager.RemoveFromRolesAsync(user, toRemove);
        }

        if (!await _roleManager.RoleExistsAsync(input.Role))
        {
            await _roleManager.CreateAsync(new IdentityRole(input.Role));
        }

        await _userManager.AddToRoleAsync(user, input.Role);
        TempData["Success"] = $"Role for {user.Email} updated to {input.Role}.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LockUser(AdminLockUserInput input)
    {
        var user = await _userManager.FindByIdAsync(input.UserId);
        if (user is null)
        {
            return NotFound();
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser is not null && string.Equals(currentUser.Id, user.Id, StringComparison.Ordinal))
        {
            TempData["Error"] = "You cannot lock your own account.";
            return RedirectToAction(nameof(Users));
        }

        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        TempData["Success"] = $"Account locked for {user.Email}.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnlockUser(AdminLockUserInput input)
    {
        var user = await _userManager.FindByIdAsync(input.UserId);
        if (user is null)
        {
            return NotFound();
        }

        await _userManager.SetLockoutEndDateAsync(user, null);
        TempData["Success"] = $"Account unlocked for {user.Email}.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Resources()
    {
        var items = await _db.Resources
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new AdminResourceListItemViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Section = r.Section,
                ResourceType = r.ResourceType,
                IsPublished = r.IsPublished,
                FileName = r.FileName,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> CreateResource()
    {
        return View(await BuildResourceFormAsync(new AdminResourceFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPdfBytes + 1024 * 100)]
    public async Task<IActionResult> CreateResource(AdminResourceFormViewModel model)
    {
        model = await BuildResourceFormAsync(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? savedFileName = null;
        if (model.UploadFile is not null)
        {
            var (ok, fileName, error) = await SavePdfAsync(model.UploadFile);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.UploadFile), error!);
                return View(model);
            }

            savedFileName = fileName;
        }

        _db.Resources.Add(new Resource
        {
            Title = model.Title.Trim(),
            Summary = model.Summary.Trim(),
            Section = model.Section,
            ResourceType = model.ResourceType,
            CategoryId = model.CategoryId,
            ExternalUrl = string.IsNullOrWhiteSpace(model.ExternalUrl) ? null : model.ExternalUrl.Trim(),
            FileName = savedFileName,
            IsPublished = model.IsPublished,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Resource created.";
        return RedirectToAction(nameof(Resources));
    }

    [HttpGet]
    public async Task<IActionResult> EditResource(int id)
    {
        var resource = await _db.Resources.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        if (resource is null)
        {
            return NotFound();
        }

        var model = await BuildResourceFormAsync(new AdminResourceFormViewModel
        {
            Id = resource.Id,
            Title = resource.Title,
            Summary = resource.Summary,
            Section = resource.Section,
            ResourceType = resource.ResourceType,
            CategoryId = resource.CategoryId,
            ExternalUrl = resource.ExternalUrl,
            IsPublished = resource.IsPublished,
            ExistingFileName = resource.FileName
        });

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPdfBytes + 1024 * 100)]
    public async Task<IActionResult> EditResource(int id, AdminResourceFormViewModel model)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == id);
        if (resource is null)
        {
            return NotFound();
        }

        model.Id = id;
        model.ExistingFileName = resource.FileName;
        model = await BuildResourceFormAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.UploadFile is not null)
        {
            var (ok, fileName, error) = await SavePdfAsync(model.UploadFile);
            if (!ok)
            {
                ModelState.AddModelError(nameof(model.UploadFile), error!);
                return View(model);
            }

            resource.FileName = fileName;
        }

        resource.Title = model.Title.Trim();
        resource.Summary = model.Summary.Trim();
        resource.Section = model.Section;
        resource.ResourceType = model.ResourceType;
        resource.CategoryId = model.CategoryId;
        resource.ExternalUrl = string.IsNullOrWhiteSpace(model.ExternalUrl) ? null : model.ExternalUrl.Trim();
        resource.IsPublished = model.IsPublished;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Resource updated.";
        return RedirectToAction(nameof(Resources));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HideResource(int id)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == id);
        if (resource is null)
        {
            return NotFound();
        }

        resource.IsPublished = false;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Resource hidden.";
        return RedirectToAction(nameof(Resources));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PublishResource(int id)
    {
        var resource = await _db.Resources.FirstOrDefaultAsync(r => r.Id == id);
        if (resource is null)
        {
            return NotFound();
        }

        resource.IsPublished = true;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Resource published.";
        return RedirectToAction(nameof(Resources));
    }

    [HttpGet]
    public async Task<IActionResult> Events()
    {
        var items = await _db.Events
            .AsNoTracking()
            .OrderByDescending(e => e.Date)
            .Select(e => new AdminEventListItemViewModel
            {
                Id = e.Id,
                Title = e.Title,
                Date = e.Date,
                Location = e.Location,
                Type = e.Type,
                IsPublished = e.IsPublished
            })
            .ToListAsync();

        return View(items);
    }

    [HttpGet]
    public IActionResult CreateEvent()
    {
        return View(BuildEventForm(new AdminEventFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(AdminEventFormViewModel model)
    {
        model = BuildEventForm(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Events.Add(new Event
        {
            Title = model.Title.Trim(),
            Date = model.Date,
            Location = model.Location.Trim(),
            Type = model.Type,
            ShortDescription = model.ShortDescription.Trim(),
            RegisterUrl = string.IsNullOrWhiteSpace(model.RegisterUrl) ? null : model.RegisterUrl.Trim(),
            IsPublished = model.IsPublished
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Event created.";
        return RedirectToAction(nameof(Events));
    }

    [HttpGet]
    public async Task<IActionResult> EditEvent(int id)
    {
        var entity = await _db.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(BuildEventForm(new AdminEventFormViewModel
        {
            Id = entity.Id,
            Title = entity.Title,
            Date = entity.Date,
            Location = entity.Location,
            Type = entity.Type,
            ShortDescription = entity.ShortDescription,
            RegisterUrl = entity.RegisterUrl,
            IsPublished = entity.IsPublished
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditEvent(int id, AdminEventFormViewModel model)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        model.Id = id;
        model = BuildEventForm(model);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        entity.Title = model.Title.Trim();
        entity.Date = model.Date;
        entity.Location = model.Location.Trim();
        entity.Type = model.Type;
        entity.ShortDescription = model.ShortDescription.Trim();
        entity.RegisterUrl = string.IsNullOrWhiteSpace(model.RegisterUrl) ? null : model.RegisterUrl.Trim();
        entity.IsPublished = model.IsPublished;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Event updated.";
        return RedirectToAction(nameof(Events));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEventPublish(int id)
    {
        var entity = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        entity.IsPublished = !entity.IsPublished;
        await _db.SaveChangesAsync();
        TempData["Success"] = entity.IsPublished ? "Event published." : "Event unpublished.";
        return RedirectToAction(nameof(Events));
    }

    [HttpGet]
    public async Task<IActionResult> Messages()
    {
        var rows = await _db.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => new
            {
                m.Id,
                m.Name,
                m.Email,
                m.Organisation,
                m.CreatedAt,
                m.IsRead,
                m.Message
            })
            .ToListAsync();

        var items = rows.Select(m => new AdminContactListItemViewModel
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Organisation = m.Organisation,
            CreatedAt = m.CreatedAt,
            IsRead = m.IsRead,
            Preview = m.Message.Length > 80 ? m.Message[..80] + "…" : m.Message
        }).ToList();

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Message(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null)
        {
            return NotFound();
        }

        if (!message.IsRead)
        {
            message.IsRead = true;
            await _db.SaveChangesAsync();
        }

        return View(new AdminContactDetailViewModel
        {
            Id = message.Id,
            Name = message.Name,
            Email = message.Email,
            Organisation = message.Organisation,
            Message = message.Message,
            CreatedAt = message.CreatedAt,
            IsRead = message.IsRead
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkMessageRead(int id)
    {
        var message = await _db.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
        if (message is null)
        {
            return NotFound();
        }

        message.IsRead = true;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Message marked as read.";
        return RedirectToAction(nameof(Message), new { id });
    }

    private async Task<AdminResourceFormViewModel> BuildResourceFormAsync(AdminResourceFormViewModel model)
    {
        var categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Number)
            .Select(c => new { c.Id, Label = c.Number + ". " + c.Name })
            .ToListAsync();

        model.SectionOptions = ResourceSections
            .Select(s => new SelectListItem(EnumDisplayHelper.GetDisplayName<ResourceSection>(s), s, s == model.Section))
            .ToList();
        model.TypeOptions = ResourceTypes
            .Select(t => new SelectListItem(t, t, t == model.ResourceType))
            .ToList();
        model.CategoryOptions =
        [
            new SelectListItem("— None —", ""),
            .. categories.Select(c => new SelectListItem(c.Label, c.Id.ToString(), model.CategoryId == c.Id))
        ];
        return model;
    }

    private static AdminEventFormViewModel BuildEventForm(AdminEventFormViewModel model)
    {
        model.TypeOptions = EventTypes
            .Select(t => new SelectListItem(t, t, t == model.Type))
            .ToList();
        return model;
    }

    private async Task<(bool Ok, string? FileName, string? Error)> SavePdfAsync(IFormFile file)
    {
        if (file.Length <= 0)
        {
            return (false, null, "Choose a PDF file to upload.");
        }

        if (file.Length > MaxPdfBytes)
        {
            return (false, null, "PDF must be 10 MB or smaller.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return (false, null, "Only PDF files are allowed.");
        }

        if (!string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            return (false, null, "Only PDF files are allowed.");
        }

        var privateRoot = Path.GetFullPath(Path.Combine(_env.ContentRootPath, "PrivateFiles"));
        Directory.CreateDirectory(privateRoot);

        var safeName = $"{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(privateRoot, safeName);

        await using (var stream = System.IO.File.Create(fullPath))
        {
            await file.CopyToAsync(stream);
        }

        return (true, safeName, null);
    }
}
