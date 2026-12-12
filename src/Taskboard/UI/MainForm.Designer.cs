namespace Taskboard.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        toolbarPanel = new Panel();
        filterComboBox = new ComboBox();
        filterLabel = new Label();
        searchTextBox = new TextBox();
        searchLabel = new Label();
        newColumnButton = new Button();
        newTaskButton = new Button();
        boardPanel = new FlowLayoutPanel();
        toolbarPanel.SuspendLayout();
        SuspendLayout();
        toolbarPanel.BackColor = Color.FromArgb(0, 82, 147);
        toolbarPanel.Controls.Add(filterComboBox);
        toolbarPanel.Controls.Add(filterLabel);
        toolbarPanel.Controls.Add(searchTextBox);
        toolbarPanel.Controls.Add(searchLabel);
        toolbarPanel.Controls.Add(newColumnButton);
        toolbarPanel.Controls.Add(newTaskButton);
        toolbarPanel.Dock = DockStyle.Top;
        toolbarPanel.Location = new Point(0, 0);
        toolbarPanel.Name = "toolbarPanel";
        toolbarPanel.Size = new Size(1000, 52);
        toolbarPanel.TabIndex = 0;
        newTaskButton.BackColor = Color.White;
        newTaskButton.FlatStyle = FlatStyle.Flat;
        newTaskButton.Location = new Point(12, 12);
        newTaskButton.Name = "newTaskButton";
        newTaskButton.Size = new Size(120, 28);
        newTaskButton.TabIndex = 0;
        newTaskButton.Text = "+ Nova tarefa";
        newTaskButton.UseVisualStyleBackColor = false;
        newTaskButton.Click += NewTaskButton_Click;
        newColumnButton.BackColor = Color.White;
        newColumnButton.FlatStyle = FlatStyle.Flat;
        newColumnButton.Location = new Point(140, 12);
        newColumnButton.Name = "newColumnButton";
        newColumnButton.Size = new Size(120, 28);
        newColumnButton.TabIndex = 1;
        newColumnButton.Text = "+ Nova coluna";
        newColumnButton.UseVisualStyleBackColor = false;
        newColumnButton.Click += NewColumnButton_Click;
        searchLabel.AutoSize = true;
        searchLabel.ForeColor = Color.White;
        searchLabel.Location = new Point(290, 17);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(45, 15);
        searchLabel.TabIndex = 2;
        searchLabel.Text = "Buscar:";
        searchTextBox.Location = new Point(342, 14);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Título ou descrição";
        searchTextBox.Size = new Size(220, 23);
        searchTextBox.TabIndex = 3;
        searchTextBox.TextChanged += FilterChanged;
        filterLabel.AutoSize = true;
        filterLabel.ForeColor = Color.White;
        filterLabel.Location = new Point(582, 17);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(40, 15);
        filterLabel.TabIndex = 4;
        filterLabel.Text = "Filtro:";
        filterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        filterComboBox.FormattingEnabled = true;
        filterComboBox.Location = new Point(628, 14);
        filterComboBox.Name = "filterComboBox";
        filterComboBox.Size = new Size(180, 23);
        filterComboBox.TabIndex = 5;
        filterComboBox.SelectedIndexChanged += FilterChanged;
        boardPanel.AutoScroll = true;
        boardPanel.BackColor = Color.FromArgb(0, 121, 191);
        boardPanel.Dock = DockStyle.Fill;
        boardPanel.Location = new Point(0, 52);
        boardPanel.Name = "boardPanel";
        boardPanel.Padding = new Padding(8);
        boardPanel.Size = new Size(1000, 548);
        boardPanel.TabIndex = 1;
        boardPanel.WrapContents = false;
        boardPanel.Resize += BoardPanel_Resize;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(boardPanel);
        Controls.Add(toolbarPanel);
        MinimumSize = new Size(840, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Taskboard";
        toolbarPanel.ResumeLayout(false);
        toolbarPanel.PerformLayout();
        ResumeLayout(false);
    }

    private Panel toolbarPanel;
    private Button newTaskButton;
    private Button newColumnButton;
    private Label searchLabel;
    private TextBox searchTextBox;
    private Label filterLabel;
    private ComboBox filterComboBox;
    private FlowLayoutPanel boardPanel;
}
