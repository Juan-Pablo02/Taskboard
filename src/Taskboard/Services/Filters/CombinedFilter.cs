using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public class CombinedFilter : ITaskFilter
{
    private readonly ITaskFilter first;
    private readonly ITaskFilter second;

    public CombinedFilter(ITaskFilter first, ITaskFilter second)
    {
        this.first = first;
        this.second = second;
    }

    public string Name => $"{first.Name} + {second.Name}";

    public bool Matches(TaskCard task) => first.Matches(task) && second.Matches(task);
}
