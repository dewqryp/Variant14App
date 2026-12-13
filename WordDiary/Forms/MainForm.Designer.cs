namespace WordDiary.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel _topPanel = null!;
    private Button _btnAdd = null!;
    private Label _lblTitle = null!;
    private FlowLayoutPanel _flowLayoutPanelWords = null!;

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
        _topPanel = new Panel();
        _btnAdd = new Button();
        _lblTitle = new Label();
        _flowLayoutPanelWords = new FlowLayoutPanel();
        _topPanel.SuspendLayout();
        SuspendLayout();

        // _topPanel
        _topPanel.Controls.Add(_btnAdd);
        _topPanel.Controls.Add(_lblTitle);
        _topPanel.Dock = DockStyle.Top;
        _topPanel.Location = new Point(0, 0);
        _topPanel.Name = "_topPanel";
        _topPanel.Padding = new Padding(12, 10, 12, 10);
        _topPanel.Size = new Size(900, 56);

        // _btnAdd
        _btnAdd.Location = new Point(12, 12);
        _btnAdd.Name = "_btnAdd";
        _btnAdd.Size = new Size(100, 32);
        _btnAdd.Text = "Добавить";
        _btnAdd.UseVisualStyleBackColor = true;
        _btnAdd.Click += BtnAdd_Click;

        // _lblTitle
        _lblTitle.AutoSize = true;
        _lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblTitle.Location = new Point(128, 16);
        _lblTitle.Name = "_lblTitle";
        _lblTitle.Text = "Дневник изучения слов";

        // _flowLayoutPanelWords
        _flowLayoutPanelWords.AutoScroll = true;
        _flowLayoutPanelWords.BackColor = Color.WhiteSmoke;
        _flowLayoutPanelWords.Dock = DockStyle.Fill;
        _flowLayoutPanelWords.Location = new Point(0, 56);
        _flowLayoutPanelWords.Name = "_flowLayoutPanelWords";
        _flowLayoutPanelWords.Padding = new Padding(8);
        _flowLayoutPanelWords.Size = new Size(900, 544);
        _flowLayoutPanelWords.TabIndex = 1;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 600);
        Controls.Add(_flowLayoutPanelWords);
        Controls.Add(_topPanel);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(560, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Дневник изучения слов";

        _topPanel.ResumeLayout(false);
        _topPanel.PerformLayout();
        ResumeLayout(false);
    }
}
