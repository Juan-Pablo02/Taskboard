using Taskboard.Domain;

namespace Taskboard.UI;

public static class PriorityDisplay
{
    private static readonly Dictionary<Priority, string> Names = new()
    {
        [Priority.Baixa] = "Baixa",
        [Priority.Media] = "Média",
        [Priority.Alta] = "Alta"
    };

    private static readonly Dictionary<Priority, Color> Colors = new()
    {
        [Priority.Baixa] = Color.SeaGreen,
        [Priority.Media] = Color.Goldenrod,
        [Priority.Alta] = Color.Firebrick
    };

    public static string[] AllNames => [.. Enum.GetValues<Priority>().Select(NameOf)];

    public static string NameOf(Priority priority) => Names[priority];

    public static Color ColorOf(Priority priority) => Colors[priority];
}
