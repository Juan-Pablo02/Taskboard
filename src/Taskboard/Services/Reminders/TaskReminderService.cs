using Taskboard.Domain;
using Taskboard.Services.Filters;

namespace Taskboard.Services.Reminders;

public class TaskReminderService
{
    private static readonly ITaskFilter[] ReminderRules = [new OverdueFilter(), new DueSoonFilter()];

    private readonly BoardService boardService;
    private readonly ITaskNotifier notifier;
    private readonly HashSet<Guid> remindedTaskIds = [];

    public TaskReminderService(BoardService boardService, ITaskNotifier notifier)
    {
        this.boardService = boardService;
        this.notifier = notifier;
        this.boardService.BoardChanged += (_, _) => RemindDueTasks();
    }

    public void RemindDueTasks()
    {
        Array.ForEach(ReminderRules, RemindTasksMatching);
    }

    private void RemindTasksMatching(ITaskFilter rule)
    {
        var tasksToRemind = boardService.UnfinishedTasks
            .Where(rule.Matches)
            .Where(IsNotReminded)
            .ToList();
        tasksToRemind.ForEach(task => Remind(task, rule.Name));
    }

    private bool IsNotReminded(TaskCard task) => !remindedTaskIds.Contains(task.Id);

    private void Remind(TaskCard task, string reason)
    {
        remindedTaskIds.Add(task.Id);
        notifier.Notify(reason, ReminderMessage(task));
    }

    private static string ReminderMessage(TaskCard task)
    {
        return $"{task.Title} — prazo {task.DueDate:dd/MM/yyyy}";
    }
}
