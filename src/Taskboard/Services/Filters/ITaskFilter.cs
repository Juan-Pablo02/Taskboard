using Taskboard.Domain;

namespace Taskboard.Services.Filters;

public interface ITaskFilter
{
    string Name { get; }

    bool Matches(TaskCard task);
}
