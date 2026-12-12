using Taskboard.Domain;

namespace Taskboard.UI;

public partial class TaskCardControl : UserControl
{
    public TaskCardControl(TaskCard task)
    {
        InitializeComponent();
        ShowTask(task);
    }

    public event EventHandler? EditRequested;
    public event EventHandler? DeleteRequested;
    public event EventHandler? MoveBackRequested;
    public event EventHandler? MoveForwardRequested;

    private void ShowTask(TaskCard task)
    {
        titleLabel.Text = task.Title;
        dueDateLabel.Text = $"Prazo: {task.DueDate:dd/MM/yyyy}";
        dueDateLabel.ForeColor = task.IsOverdue(DateTime.Today) ? Color.Firebrick : Color.DimGray;
        priorityLabel.Text = $"Prioridade: {PriorityDisplay.NameOf(task.Priority)}";
        priorityStrip.BackColor = PriorityDisplay.ColorOf(task.Priority);
        toolTip.SetToolTip(titleLabel, task.Description);
    }

    private void EditButton_Click(object? sender, EventArgs e) => EditRequested?.Invoke(this, EventArgs.Empty);

    private void DeleteButton_Click(object? sender, EventArgs e) => DeleteRequested?.Invoke(this, EventArgs.Empty);

    private void BackButton_Click(object? sender, EventArgs e) => MoveBackRequested?.Invoke(this, EventArgs.Empty);

    private void ForwardButton_Click(object? sender, EventArgs e) => MoveForwardRequested?.Invoke(this, EventArgs.Empty);
}
