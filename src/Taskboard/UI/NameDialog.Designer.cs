namespace Taskboard.UI;

partial class NameDialog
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
        nameLabel = new Label();
        nameTextBox = new TextBox();
        okButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(16, 16);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(98, 15);
        nameLabel.TabIndex = 0;
        nameLabel.Text = "Nome da coluna";
        nameTextBox.Location = new Point(16, 36);
        nameTextBox.MaxLength = 40;
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(288, 23);
        nameTextBox.TabIndex = 1;
        nameTextBox.TextChanged += NameTextBox_TextChanged;
        okButton.DialogResult = DialogResult.OK;
        okButton.Location = new Point(136, 76);
        okButton.Name = "okButton";
        okButton.Size = new Size(80, 30);
        okButton.TabIndex = 2;
        okButton.Text = "OK";
        okButton.UseVisualStyleBackColor = true;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(224, 76);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(80, 30);
        cancelButton.TabIndex = 3;
        cancelButton.Text = "Cancelar";
        cancelButton.UseVisualStyleBackColor = true;
        AcceptButton = okButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(320, 120);
        Controls.Add(cancelButton);
        Controls.Add(okButton);
        Controls.Add(nameTextBox);
        Controls.Add(nameLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "NameDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Coluna";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label nameLabel;
    private TextBox nameTextBox;
    private Button okButton;
    private Button cancelButton;
}
