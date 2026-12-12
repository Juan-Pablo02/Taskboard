using Microsoft.Toolkit.Uwp.Notifications;
using Taskboard.Services;

namespace Taskboard.Infrastructure;

public class WindowsToastNotifier : ITaskNotifier
{
    public void Notify(string title, string message)
    {
        new ToastContentBuilder()
            .AddText(title)
            .AddText(message)
            .Show();
    }
}
