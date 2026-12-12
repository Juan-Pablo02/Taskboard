using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class DueSoonFilter : ITaskFilter
{
    private const int DaysAhead = 1;

    public string Name => "Vencem até amanhã";

    public bool Matches(TaskCard task)
    {
        var today = DateTime.Today;
        return task.DueDate.Date >= today && task.DueDate.Date <= today.AddDays(DaysAhead);
    }
}
