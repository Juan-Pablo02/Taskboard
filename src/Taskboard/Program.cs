using Taskboard.Infrastructure;
using Taskboard.Services;
using Taskboard.Services.Reminders;
using Taskboard.UI;

namespace Taskboard;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var boardService = new BoardService(new JsonBoardRepository(DataFilePath()));
        var reminderService = new TaskReminderService(boardService, new WindowsToastNotifier());
        reminderService.RemindDueTasks();
        Application.Run(new MainForm(boardService));
    }

    private static string DataFilePath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "Taskboard", "board.json");
    }
}
