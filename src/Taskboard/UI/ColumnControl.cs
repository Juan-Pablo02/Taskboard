namespace Taskboard.UI;

public partial class ColumnControl : UserControl
{
    public ColumnControl(string title)
    {
        InitializeComponent();
        titleLabel.Text = title;
    }

    public event EventHandler? RenameRequested;

    public void AddCards(IEnumerable<TaskCardControl> cards)
    {
        cardsPanel.Controls.AddRange(cards.ToArray());
    }

    private void RenameButton_Click(object? sender, EventArgs e)
    {
        RenameRequested?.Invoke(this, EventArgs.Empty);
    }
}
