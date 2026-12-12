namespace Taskboard.UI;

partial class TaskForm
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
        titleLabel = new Label();
        titleTextBox = new TextBox();
        descriptionLabel = new Label();
        descriptionTextBox = new TextBox();
        dueDateLabel = new Label();
        dueDatePicker = new DateTimePicker();
        priorityLabel = new Label();
        priorityComboBox = new ComboBox();
        createdAtLabel = new Label();
        saveButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Location = new Point(16, 16);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(37, 15);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Título";
        titleTextBox.Location = new Point(16, 36);
        titleTextBox.MaxLength = 100;
        titleTextBox.Name = "titleTextBox";
        titleTextBox.Size = new Size(348, 23);
        titleTextBox.TabIndex = 1;
        titleTextBox.TextChanged += TitleTextBox_TextChanged;
        descriptionLabel.AutoSize = true;
        descriptionLabel.Location = new Point(16, 70);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(58, 15);
        descriptionLabel.TabIndex = 2;
        descriptionLabel.Text = "Descrição";
        descriptionTextBox.AcceptsReturn = true;
        descriptionTextBox.Location = new Point(16, 90);
        descriptionTextBox.Multiline = true;
        descriptionTextBox.Name = "descriptionTextBox";
        descriptionTextBox.ScrollBars = ScrollBars.Vertical;
        descriptionTextBox.Size = new Size(348, 90);
        descriptionTextBox.TabIndex = 3;
        dueDateLabel.AutoSize = true;
        dueDateLabel.Location = new Point(16, 192);
        dueDateLabel.Name = "dueDateLabel";
        dueDateLabel.Size = new Size(36, 15);
        dueDateLabel.TabIndex = 4;
        dueDateLabel.Text = "Prazo";
        dueDatePicker.Format = DateTimePickerFormat.Short;
        dueDatePicker.Location = new Point(16, 212);
        dueDatePicker.Name = "dueDatePicker";
        dueDatePicker.Size = new Size(168, 23);
        dueDatePicker.TabIndex = 5;
        priorityLabel.AutoSize = true;
        priorityLabel.Location = new Point(196, 192);
        priorityLabel.Name = "priorityLabel";
        priorityLabel.Size = new Size(61, 15);
        priorityLabel.TabIndex = 6;
        priorityLabel.Text = "Prioridade";
        priorityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        priorityComboBox.FormattingEnabled = true;
        priorityComboBox.Location = new Point(196, 212);
        priorityComboBox.Name = "priorityComboBox";
        priorityComboBox.Size = new Size(168, 23);
        priorityComboBox.TabIndex = 7;
        createdAtLabel.AutoSize = true;
        createdAtLabel.ForeColor = Color.DimGray;
        createdAtLabel.Location = new Point(16, 248);
        createdAtLabel.Name = "createdAtLabel";
        createdAtLabel.Size = new Size(68, 15);
        createdAtLabel.TabIndex = 8;
        createdAtLabel.Text = "Criada em: ";
        saveButton.DialogResult = DialogResult.OK;
        saveButton.Location = new Point(196, 282);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(80, 30);
        saveButton.TabIndex = 9;
        saveButton.Text = "Salvar";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += SaveButton_Click;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(284, 282);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(80, 30);
        cancelButton.TabIndex = 10;
        cancelButton.Text = "Cancelar";
        cancelButton.UseVisualStyleBackColor = true;
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(380, 328);
        Controls.Add(cancelButton);
        Controls.Add(saveButton);
        Controls.Add(createdAtLabel);
        Controls.Add(priorityComboBox);
        Controls.Add(priorityLabel);
        Controls.Add(dueDatePicker);
        Controls.Add(dueDateLabel);
        Controls.Add(descriptionTextBox);
        Controls.Add(descriptionLabel);
        Controls.Add(titleTextBox);
        Controls.Add(titleLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TaskForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tarefa";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label titleLabel;
    private TextBox titleTextBox;
    private Label descriptionLabel;
    private TextBox descriptionTextBox;
    private Label dueDateLabel;
    private DateTimePicker dueDatePicker;
    private Label priorityLabel;
    private ComboBox priorityComboBox;
    private Label createdAtLabel;
    private Button saveButton;
    private Button cancelButton;
}
