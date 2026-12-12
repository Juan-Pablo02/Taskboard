namespace Taskboard.UI;

public partial class NameDialog : Form
{
    public NameDialog(string caption, string currentName)
    {
        InitializeComponent();
        Text = caption;
        nameTextBox.Text = currentName;
        UpdateOkButton();
    }

    public string EnteredName => nameTextBox.Text.Trim();

    private void UpdateOkButton()
    {
        okButton.Enabled = EnteredName.Length > 0;
    }

    private void NameTextBox_TextChanged(object? sender, EventArgs e)
    {
        UpdateOkButton();
    }
}
