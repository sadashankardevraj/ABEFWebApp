using System.Net;
using System.Text.RegularExpressions;
using ABEFWebApp.Data;
using ABEFWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABEFWebApp.Controllers;

public class SearchController : Controller
{
    private readonly ApplicationDbContext _db;

    public SearchController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet("/Search")]
    public async Task<IActionResult> Index(string? q)
    {
        var query = (q ?? string.Empty).Trim();
        var hasQuery = query.Length > 0;
        var groups = new List<SearchResultGroupViewModel>();

        if (hasQuery)
        {
            var term = query.ToLowerInvariant();

            var categoryRows = await _db.Categories
                .AsNoTracking()
                .Where(c =>
                    c.Name.ToLower().Contains(term)
                    || c.ShortDescription.ToLower().Contains(term)
                    || (c.Purpose != null && c.Purpose.ToLower().Contains(term)))
                .OrderBy(c => c.Number)
                .Select(c => new { c.Number, c.Name, c.ShortDescription })
                .ToListAsync();

            var categories = categoryRows
                .Select(c => new SearchResultItemViewModel
                {
                    Title = $"Category {c.Number}: {c.Name}",
                    Snippet = c.ShortDescription,
                    Url = Url.Action("Details", "Categories", new { number = c.Number }) ?? "#"
                })
                .ToList();

            if (categories.Count > 0)
            {
                groups.Add(new SearchResultGroupViewModel { Type = "Categories", Results = categories });
            }

            var itemRows = await _db.Items
                .AsNoTracking()
                .Where(i =>
                    i.Code.ToLower().Contains(term)
                    || i.Name.ToLower().Contains(term)
                    || i.ShortDescription.ToLower().Contains(term))
                .OrderBy(i => i.Code)
                .Select(i => new { i.Code, i.Name, i.ShortDescription })
                .ToListAsync();

            var items = itemRows
                .Select(i => new SearchResultItemViewModel
                {
                    Title = $"{i.Code} — {i.Name}",
                    Snippet = i.ShortDescription,
                    Url = Url.Action("Details", "Items", new { code = i.Code }) ?? "#"
                })
                .ToList();

            if (items.Count > 0)
            {
                groups.Add(new SearchResultGroupViewModel { Type = "Items", Results = items });
            }

            var principleRows = await _db.Principles
                .AsNoTracking()
                .Where(p =>
                    p.Name.ToLower().Contains(term)
                    || p.ShortDescription.ToLower().Contains(term)
                    || (p.Explanation != null && p.Explanation.ToLower().Contains(term)))
                .OrderBy(p => p.Number)
                .Select(p => new { p.Number, p.Name, p.ShortDescription })
                .ToListAsync();

            var principles = principleRows
                .Select(p => new SearchResultItemViewModel
                {
                    Title = $"Principle {p.Number}: {p.Name}",
                    Snippet = p.ShortDescription,
                    Url = Url.Action("Details", "Principles", new { number = p.Number }) ?? "#"
                })
                .ToList();

            if (principles.Count > 0)
            {
                groups.Add(new SearchResultGroupViewModel { Type = "Principles", Results = principles });
            }

            var eventRows = await _db.Events
                .AsNoTracking()
                .Where(e =>
                    e.IsPublished
                    && (e.Title.ToLower().Contains(term)
                        || e.ShortDescription.ToLower().Contains(term)))
                .OrderBy(e => e.Date)
                .Select(e => new { e.Title, e.ShortDescription })
                .ToListAsync();

            var events = eventRows
                .Select(e => new SearchResultItemViewModel
                {
                    Title = e.Title,
                    Snippet = e.ShortDescription,
                    Url = Url.Action("Index", "Events") ?? "#"
                })
                .ToList();

            if (events.Count > 0)
            {
                groups.Add(new SearchResultGroupViewModel { Type = "Events", Results = events });
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var resourceRows = await _db.Resources
                    .AsNoTracking()
                    .Where(r =>
                        r.IsPublished
                        && (r.Title.ToLower().Contains(term)
                            || r.Summary.ToLower().Contains(term)))
                    .OrderBy(r => r.Title)
                    .Select(r => new { r.Id, r.Title, r.Summary })
                    .ToListAsync();

                var resources = resourceRows
                    .Select(r => new SearchResultItemViewModel
                    {
                        Title = r.Title,
                        Snippet = r.Summary,
                        Url = Url.Action("Resource", "KnowledgeHub", new { id = r.Id }) ?? "#"
                    })
                    .ToList();

                if (resources.Count > 0)
                {
                    groups.Add(new SearchResultGroupViewModel { Type = "Resources", Results = resources });
                }
            }
        }

        return View(new SearchViewModel
        {
            Query = query,
            HasQuery = hasQuery,
            TotalCount = groups.Sum(g => g.Count),
            Groups = groups
        });
    }

    public static string Highlight(string? text, string query)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var encoded = WebUtility.HtmlEncode(text);
        if (string.IsNullOrWhiteSpace(query))
        {
            return encoded;
        }

        var words = query
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(w => w.Length)
            .ToList();

        foreach (var word in words)
        {
            var pattern = Regex.Escape(WebUtility.HtmlEncode(word));
            if (string.IsNullOrEmpty(pattern))
            {
                continue;
            }

            encoded = Regex.Replace(
                encoded,
                pattern,
                m => $"<mark class=\"search-hit\">{m.Value}</mark>",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        return encoded;
    }
}
