namespace ABEFWebApp.Models.ViewModels;

public class SearchViewModel
{
    public string Query { get; init; } = string.Empty;

    public bool HasQuery { get; init; }

    public int TotalCount { get; init; }

    public IReadOnlyList<SearchResultGroupViewModel> Groups { get; init; } = [];
}

public class SearchResultGroupViewModel
{
    public string Type { get; init; } = string.Empty;

    public IReadOnlyList<SearchResultItemViewModel> Results { get; init; } = [];

    public int Count => Results.Count;
}

public class SearchResultItemViewModel
{
    public string Title { get; init; } = string.Empty;

    public string Snippet { get; init; } = string.Empty;

    public string Url { get; init; } = string.Empty;
}
