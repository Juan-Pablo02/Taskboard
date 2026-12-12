using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class AllTasksFilter : ITaskFilter
{
    public string Name => "Todas as tarefas";

    public bool Matches(TaskCard task) => true;
}
