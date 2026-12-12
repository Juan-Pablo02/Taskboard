using Taskboard.Domain;
using Taskboard.Services;

namespace Taskboard.UI;

public partial class TaskForm : Form
{
    private readonly TaskCard originalTask;

    public TaskForm(TaskCard task)
    {
        InitializeComponent();
        originalTask = task;
        EditedTask = task;
        ShowTask(task);
    }

    public TaskCard EditedTask { get; private set; }

    private void ShowTask(TaskCard task)
    {
        priorityComboBox.Items.AddRange(PriorityDisplay.AllNames);
        titleTextBox.Text = task.Title;
        descriptionTextBox.Text = task.Description;
        dueDatePicker.Value = task.DueDate;
        priorityComboBox.SelectedIndex = (int)task.Priority;
        createdAtLabel.Text = $"Criada em: {task.CreatedAt:dd/MM/yyyy HH:mm}";
        UpdateSaveButton();
    }

    private void UpdateSaveButton()
    {
        saveButton.Enabled = !string.IsNullOrWhiteSpace(titleTextBox.Text);
    }

    private void TitleTextBox_TextChanged(object? sender, EventArgs e)
    {
        UpdateSaveButton();
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        EditedTask = TaskCardBuilder.From(originalTask)
            .WithTitle(titleTextBox.Text)
            .WithDescription(descriptionTextBox.Text)
            .WithDueDate(dueDatePicker.Value)
            .WithPriority((Priority)priorityComboBox.SelectedIndex)
            .Build();
    }
}
