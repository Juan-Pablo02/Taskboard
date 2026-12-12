using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class OverdueFilter : ITaskFilter
{
    public string Name => "Atrasadas";

    public bool Matches(TaskCard task) => task.IsOverdue(DateTime.Today);
}
