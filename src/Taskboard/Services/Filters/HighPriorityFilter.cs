using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class HighPriorityFilter : ITaskFilter
{
    public string Name => "Prioridade alta";

    public bool Matches(TaskCard task) => task.Priority == Priority.Alta;
}
