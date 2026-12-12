using Taskboard.Domain;
using Taskboard.Services;
using Taskboard.Services.Filters;

namespace Taskboard.UI;

public partial class MainForm : Form
{
    private const int ColumnBottomSpace = 40;

    private readonly BoardService boardService;

    public MainForm(BoardService boardService)
    {
        InitializeComponent();
        this.boardService = boardService;
        this.boardService.BoardChanged += (_, _) => BeginInvoke(new MethodInvoker(RenderBoard));
        filterComboBox.DisplayMember = nameof(ITaskFilter.Name);
        filterComboBox.DataSource = TaskFilterCatalog.All;
        RenderBoard();
    }

    private void RenderBoard()
    {
        boardPanel.SuspendLayout();
        RemoveColumnControls();
        boardPanel.Controls.AddRange([.. boardService.Columns.Select(CreateColumnControl)]);
        boardPanel.ResumeLayout();
    }

    private void RemoveColumnControls()
    {
        var oldControls = boardPanel.Controls.Cast<Control>().ToList();
        oldControls.ForEach(control => control.Dispose());
    }

    private ColumnControl CreateColumnControl(BoardColumn column)
    {
        var tasks = boardService.GetTasks(column.Id, CurrentFilter);
        var columnControl = new ColumnControl($"{column.Name} ({tasks.Count})")
        {
            Height = ColumnHeight()
        };
        columnControl.RenameRequested += (_, _) => RenameColumn(column);
        columnControl.AddCards(tasks.Select(CreateCardControl));
        return columnControl;
    }

    private TaskCardControl CreateCardControl(TaskCard task)
    {
        var card = new TaskCardControl(task);
        card.EditRequested += (_, _) => OpenTaskEditor(task);
        card.DeleteRequested += (_, _) => boardService.DeleteTask(task.Id);
        card.MoveBackRequested += (_, _) => boardService.MoveTaskBack(task.Id);
        card.MoveForwardRequested += (_, _) => boardService.MoveTaskForward(task.Id);
        return card;
    }

    private ITaskFilter CurrentFilter
    {
        get
        {
            var selectedFilter = filterComboBox.SelectedItem as ITaskFilter ?? new AllTasksFilter();
            return new CombinedFilter(new TextSearchFilter(searchTextBox.Text), selectedFilter);
        }
    }

    private int ColumnHeight()
    {
        return boardPanel.ClientSize.Height - ColumnBottomSpace;
    }

    private void OpenTaskEditor(TaskCard task)
    {
        using var taskForm = new TaskForm(task);
        if (taskForm.ShowDialog(this) == DialogResult.OK)
            boardService.SaveTask(taskForm.EditedTask);
    }

    private void RenameColumn(BoardColumn column)
    {
        using var nameDialog = new NameDialog("Renomear coluna", column.Name);
        if (nameDialog.ShowDialog(this) == DialogResult.OK)
            boardService.RenameColumn(column.Id, nameDialog.EnteredName);
    }

    private void NewTaskButton_Click(object? sender, EventArgs e)
    {
        OpenTaskEditor(boardService.CreateDraftTask());
    }

    private void NewColumnButton_Click(object? sender, EventArgs e)
    {
        using var nameDialog = new NameDialog("Nova coluna", string.Empty);
        if (nameDialog.ShowDialog(this) == DialogResult.OK)
            boardService.AddColumn(nameDialog.EnteredName);
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        RenderBoard();
    }

    private void BoardPanel_Resize(object? sender, EventArgs e)
    {
        var height = ColumnHeight();
        boardPanel.Controls.Cast<Control>().ToList().ForEach(column => column.Height = height);
    }
}
