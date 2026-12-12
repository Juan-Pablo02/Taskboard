namespace Taskboard.Services;

public interface ITaskNotifier
{
    void Notify(string title, string message);
}
