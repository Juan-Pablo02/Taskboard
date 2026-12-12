namespace Taskboard.Services.Filters;

public static class TaskFilterCatalog
{
    public static IReadOnlyList<ITaskFilter> All { get; } = new ITaskFilter[]
    {
        new AllTasksFilter(),
        new HighPriorityFilter(),
        new OverdueFilter(),
        new DueThisWeekFilter()
    };
}
