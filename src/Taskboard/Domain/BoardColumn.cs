namespace Taskboard.Domain;

public class BoardColumn
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
}
