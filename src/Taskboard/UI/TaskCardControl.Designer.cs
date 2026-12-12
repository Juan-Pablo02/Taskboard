namespace Taskboard.UI;

partial class TaskCardControl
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
        components = new System.ComponentModel.Container();
        priorityStrip = new Panel();
        titleLabel = new Label();
        dueDateLabel = new Label();
        priorityLabel = new Label();
        backButton = new Button();
        forwardButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        toolTip = new ToolTip(components);
        SuspendLayout();
        priorityStrip.BackColor = Color.Goldenrod;
        priorityStrip.Dock = DockStyle.Left;
        priorityStrip.Location = new Point(0, 0);
        priorityStrip.Name = "priorityStrip";
        priorityStrip.Size = new Size(6, 112);
        priorityStrip.TabIndex = 0;
        titleLabel.AutoEllipsis = true;
        titleLabel.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        titleLabel.Location = new Point(14, 6);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(204, 20);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Título da tarefa";
        dueDateLabel.ForeColor = Color.DimGray;
        dueDateLabel.Location = new Point(14, 30);
        dueDateLabel.Name = "dueDateLabel";
        dueDateLabel.Size = new Size(204, 18);
        dueDateLabel.TabIndex = 2;
        dueDateLabel.Text = "Prazo: 01/01/2026";
        priorityLabel.ForeColor = Color.DimGray;
        priorityLabel.Location = new Point(14, 50);
        priorityLabel.Name = "priorityLabel";
        priorityLabel.Size = new Size(204, 18);
        priorityLabel.TabIndex = 3;
        priorityLabel.Text = "Prioridade: Média";
        backButton.FlatStyle = FlatStyle.Flat;
        backButton.Location = new Point(14, 76);
        backButton.Name = "backButton";
        backButton.Size = new Size(32, 26);
        backButton.TabIndex = 4;
        backButton.Text = "◀";
        toolTip.SetToolTip(backButton, "Mover para a coluna anterior");
        backButton.UseVisualStyleBackColor = true;
        backButton.Click += BackButton_Click;
        forwardButton.FlatStyle = FlatStyle.Flat;
        forwardButton.Location = new Point(50, 76);
        forwardButton.Name = "forwardButton";
        forwardButton.Size = new Size(32, 26);
        forwardButton.TabIndex = 5;
        forwardButton.Text = "▶";
        toolTip.SetToolTip(forwardButton, "Mover para a próxima coluna");
        forwardButton.UseVisualStyleBackColor = true;
        forwardButton.Click += ForwardButton_Click;
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.Location = new Point(98, 76);
        editButton.Name = "editButton";
        editButton.Size = new Size(58, 26);
        editButton.TabIndex = 6;
        editButton.Text = "Editar";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += EditButton_Click;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.ForeColor = Color.Firebrick;
        deleteButton.Location = new Point(160, 76);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(58, 26);
        deleteButton.TabIndex = 7;
        deleteButton.Text = "Excluir";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += DeleteButton_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(deleteButton);
        Controls.Add(editButton);
        Controls.Add(forwardButton);
        Controls.Add(backButton);
        Controls.Add(priorityLabel);
        Controls.Add(dueDateLabel);
        Controls.Add(titleLabel);
        Controls.Add(priorityStrip);
        Margin = new Padding(3, 3, 3, 6);
        Name = "TaskCardControl";
        Size = new Size(226, 112);
        ResumeLayout(false);
    }

    private Panel priorityStrip;
    private Label titleLabel;
    private Label dueDateLabel;
    private Label priorityLabel;
    private Button backButton;
    private Button forwardButton;
    private Button editButton;
    private Button deleteButton;
    private ToolTip toolTip;
}
