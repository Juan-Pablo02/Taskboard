using Taskboard.Domain;
using Taskboard.Services.Filters;

namespace Taskboard.Services;

public class BoardService
{
    private const int Forward = 1;
    private const int Back = -1;

    private readonly IBoardRepository repository;
    private readonly Board board;

    public BoardService(IBoardRepository repository)
    {
        this.repository = repository;
        board = repository.Load();
    }

    public event EventHandler? BoardChanged;

    public IReadOnlyList<BoardColumn> Columns => board.Columns;

    public IEnumerable<TaskCard> UnfinishedTasks => board.UnfinishedTasks();

    public IReadOnlyList<TaskCard> GetTasks(Guid columnId, ITaskFilter filter)
    {
        return board.TasksIn(columnId)
            .Where(filter.Matches)
            .OrderByDescending(task => task.Priority)
            .ThenBy(task => task.DueDate)
            .ToList();
    }

    public TaskCard CreateDraftTask()
    {
        return new TaskCardBuilder().InColumn(board.Columns[0].Id).Build();
    }

    public void SaveTask(TaskCard task)
    {
        board.ReplaceTask(task);
        Commit();
    }

    public void DeleteTask(Guid taskId)
    {
        board.RemoveTask(taskId);
        Commit();
    }

    public void MoveTaskForward(Guid taskId) => MoveTask(taskId, Forward);

    public void MoveTaskBack(Guid taskId) => MoveTask(taskId, Back);

    public void AddColumn(string name)
    {
        board.Columns.Add(new BoardColumn { Name = name.Trim() });
        Commit();
    }

    public void RenameColumn(Guid columnId, string newName)
    {
        board.FindColumn(columnId).Name = newName.Trim();
        Commit();
    }

    private void MoveTask(Guid taskId, int offset)
    {
        var task = board.FindTask(taskId);
        task.ColumnId = board.NeighborColumn(task.ColumnId, offset).Id;
        Commit();
    }

    private void Commit()
    {
        repository.Save(board);
        BoardChanged?.Invoke(this, EventArgs.Empty);
    }
}
