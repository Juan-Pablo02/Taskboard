using Taskboard.Domain;

namespace Taskboard.Services;

public class TaskCardBuilder
{
    private Guid id = Guid.NewGuid();
    private DateTime createdAt = DateTime.Now;
    private Guid columnId;
    private string title = string.Empty;
    private string description = string.Empty;
    private DateTime dueDate = DateTime.Today.AddDays(7);
    private Priority priority = Priority.Media;

    public static TaskCardBuilder From(TaskCard task)
    {
        return new TaskCardBuilder
        {
            id = task.Id,
            createdAt = task.CreatedAt,
            columnId = task.ColumnId,
            title = task.Title,
            description = task.Description,
            dueDate = task.DueDate,
            priority = task.Priority
        };
    }

    public TaskCardBuilder InColumn(Guid targetColumnId)
    {
        columnId = targetColumnId;
        return this;
    }

    public TaskCardBuilder WithTitle(string newTitle)
    {
        title = newTitle.Trim();
        return this;
    }

    public TaskCardBuilder WithDescription(string newDescription)
    {
        description = newDescription.Trim();
        return this;
    }

    public TaskCardBuilder WithDueDate(DateTime newDueDate)
    {
        dueDate = newDueDate.Date;
        return this;
    }

    public TaskCardBuilder WithPriority(Priority newPriority)
    {
        priority = newPriority;
        return this;
    }

    public TaskCard Build()
    {
        return new TaskCard
        {
            Id = id,
            CreatedAt = createdAt,
            ColumnId = columnId,
            Title = title,
            Description = description,
            DueDate = dueDate,
            Priority = priority
        };
    }
}
