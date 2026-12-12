namespace Taskboard.Domain;

public class TaskCard
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime DueDate { get; init; }
    public Priority Priority { get; init; }
    public Guid ColumnId { get; set; }

    public bool IsOverdue(DateTime today) => DueDate.Date < today.Date;
}
