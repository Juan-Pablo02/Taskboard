namespace Taskboard.Domain;

public class Board
{
    private static readonly string[] DefaultColumnNames = ["Pendentes", "Em andamento", "Concluídas"];

    public List<BoardColumn> Columns { get; init; } = [];
    public List<TaskCard> Tasks { get; init; } = [];

    public static Board CreateDefault()
    {
        var board = new Board();
        board.Columns.AddRange(DefaultColumnNames.Select(name => new BoardColumn { Name = name }));
        return board;
    }

    public IEnumerable<TaskCard> TasksIn(Guid columnId) => Tasks.Where(task => task.ColumnId == columnId);

    public IEnumerable<TaskCard> UnfinishedTasks() => Tasks.Where(task => task.ColumnId != Columns[^1].Id);

    public TaskCard FindTask(Guid taskId) => Tasks.First(task => task.Id == taskId);

    public BoardColumn FindColumn(Guid columnId) => Columns.First(column => column.Id == columnId);

    public void ReplaceTask(TaskCard task)
    {
        RemoveTask(task.Id);
        Tasks.Add(task);
    }

    public void RemoveTask(Guid taskId) => Tasks.RemoveAll(task => task.Id == taskId);

    public BoardColumn NeighborColumn(Guid columnId, int offset)
    {
        var currentIndex = Columns.FindIndex(column => column.Id == columnId);
        var targetIndex = Math.Clamp(currentIndex + offset, 0, Columns.Count - 1);
        return Columns[targetIndex];
    }
}
