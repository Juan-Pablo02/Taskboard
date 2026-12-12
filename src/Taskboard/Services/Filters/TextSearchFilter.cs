using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class TextSearchFilter : ITaskFilter
{
    private readonly string searchText;

    public TextSearchFilter(string searchText) => this.searchText = searchText.Trim();

    public string Name => $"Busca: {searchText}";

    public bool Matches(TaskCard task) => Contains(task.Title) || Contains(task.Description);

    private bool Contains(string text) => text.Contains(searchText, StringComparison.OrdinalIgnoreCase);
}
