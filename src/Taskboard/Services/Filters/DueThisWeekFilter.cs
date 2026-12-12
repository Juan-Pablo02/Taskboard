using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class DueThisWeekFilter : ITaskFilter
{
    private const int DaysAhead = 7;

    public string Name => "Vencem em 7 dias";

    public bool Matches(TaskCard task)
    {
        var today = DateTime.Today;
        return task.DueDate.Date >= today && task.DueDate.Date <= today.AddDays(DaysAhead);
    }
}
