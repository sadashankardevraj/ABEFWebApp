using ABEFWebApp.Data;
using ABEFWebApp.Models;
using ABEFWebApp.Models.ViewModels;
using ABEFWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABEFWebApp.Controllers;

[Authorize(Roles = "Evaluator,Admin")]
public class EvaluatorController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ResultsService _resultsService;

    public EvaluatorController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        ResultsService resultsService)
    {
        _db = db;
        _userManager = userManager;
        _resultsService = resultsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _db.Assessments
            .AsNoTracking()
            .Where(a => a.Status == "Submitted" && a.SubmittedAt != null)
            .OrderByDescending(a => a.SubmittedAt)
            .Select(a => new
            {
                a.Id,
                a.OrganisationName,
                a.UserId,
                SubmittedAt = a.SubmittedAt!.Value
            })
            .ToListAsync();

        var userIds = rows.Select(r => r.UserId).Distinct().ToList();
        var users = await _userManager.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id);

        var scores = await _resultsService.GetOverallScoresAsync(rows.Select(r => r.Id).ToList());

        var items = rows.Select(r =>
        {
            users.TryGetValue(r.UserId, out var user);
            scores.TryGetValue(r.Id, out var score);
            var name = user is null
                ? "Unknown user"
                : $"{user.FirstName} {user.LastName}".Trim();

            return new EvaluatorAssessmentListItemViewModel
            {
                Id = r.Id,
                OrganisationName = r.OrganisationName,
                UserName = string.IsNullOrWhiteSpace(name) ? (user?.Email ?? "Unknown user") : name,
                SubmittedAt = r.SubmittedAt,
                OverallPercentage = score?.OverallPercentage ?? 0m,
                OverallLevel = score?.OverallLevel ?? "Not evident"
            };
        }).ToList();

        return View(items);
    }

    /// <summary>Legacy URL kept so /Evaluator/View/{id} still works.</summary>
    [HttpGet]
    public Task<IActionResult> View(int id) => Review(id);

    [HttpGet]
    public async Task<IActionResult> Review(int id)
    {
        var viewModel = await _resultsService.BuildForSubmittedAsync(id);
        if (viewModel is null)
        {
            return NotFound();
        }

        viewModel.IsEvaluatorView = true;
        return base.View("~/Views/Assessment/Results.cshtml", viewModel);
    }
}
