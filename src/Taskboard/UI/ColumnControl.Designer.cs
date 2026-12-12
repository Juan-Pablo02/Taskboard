namespace Taskboard.UI;

partial class ColumnControl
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
        headerPanel = new Panel();
        titleLabel = new Label();
        renameButton = new Button();
        cardsPanel = new FlowLayoutPanel();
        headerPanel.SuspendLayout();
        SuspendLayout();
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(renameButton);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(6, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(248, 34);
        headerPanel.TabIndex = 0;
        titleLabel.AutoEllipsis = true;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        titleLabel.Location = new Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(216, 34);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Coluna";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        renameButton.Dock = DockStyle.Right;
        renameButton.FlatAppearance.BorderSize = 0;
        renameButton.FlatStyle = FlatStyle.Flat;
        renameButton.Location = new Point(216, 0);
        renameButton.Name = "renameButton";
        renameButton.Size = new Size(32, 34);
        renameButton.TabIndex = 1;
        renameButton.Text = "✎";
        renameButton.UseVisualStyleBackColor = true;
        renameButton.Click += RenameButton_Click;
        cardsPanel.AutoScroll = true;
        cardsPanel.Dock = DockStyle.Fill;
        cardsPanel.FlowDirection = FlowDirection.TopDown;
        cardsPanel.Location = new Point(6, 40);
        cardsPanel.Name = "cardsPanel";
        cardsPanel.Size = new Size(248, 454);
        cardsPanel.TabIndex = 1;
        cardsPanel.WrapContents = false;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 236, 240);
        Controls.Add(cardsPanel);
        Controls.Add(headerPanel);
        Margin = new Padding(6);
        Name = "ColumnControl";
        Padding = new Padding(6);
        Size = new Size(260, 500);
        headerPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel headerPanel;
    private Label titleLabel;
    private Button renameButton;
    private FlowLayoutPanel cardsPanel;
}
