namespace WordDiary.Forms;

partial class WordEditForm
{
    private System.ComponentModel.IContainer components = null;

    private Label _lblForeignWord = null!;
    private TextBox _txtForeignWord = null!;
    private Label _lblTranslation = null!;
    private TextBox _txtTranslation = null!;
    private Label _lblExample = null!;
    private TextBox _txtExample = null!;
    private CheckBox _chkLearned = null!;
    private Button _btnSave = null!;
    private Button _btnCancel = null!;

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
        _lblForeignWord = new Label();
        _txtForeignWord = new TextBox();
        _lblTranslation = new Label();
        _txtTranslation = new TextBox();
        _lblExample = new Label();
        _txtExample = new TextBox();
        _chkLearned = new CheckBox();
        _btnSave = new Button();
        _btnCancel = new Button();
        SuspendLayout();

        // _lblForeignWord
        _lblForeignWord.AutoSize = true;
        _lblForeignWord.Location = new Point(16, 15);
        _lblForeignWord.Name = "_lblForeignWord";
        _lblForeignWord.Text = "Иностранное слово:";

        // _txtForeignWord
        _txtForeignWord.Location = new Point(16, 38);
        _txtForeignWord.MaxLength = 100;
        _txtForeignWord.Name = "_txtForeignWord";
        _txtForeignWord.Size = new Size(356, 23);
        _txtForeignWord.TabIndex = 0;

        // _lblTranslation
        _lblTranslation.AutoSize = true;
        _lblTranslation.Location = new Point(16, 75);
        _lblTranslation.Name = "_lblTranslation";
        _lblTranslation.Text = "Перевод:";

        // _txtTranslation
        _txtTranslation.Location = new Point(16, 98);
        _txtTranslation.MaxLength = 200;
        _txtTranslation.Name = "_txtTranslation";
        _txtTranslation.Size = new Size(356, 23);
        _txtTranslation.TabIndex = 1;

        // _lblExample
        _lblExample.AutoSize = true;
        _lblExample.Location = new Point(16, 135);
        _lblExample.Name = "_lblExample";
        _lblExample.Text = "Пример фразы:";

        // _txtExample
        _txtExample.Location = new Point(16, 158);
        _txtExample.MaxLength = 500;
        _txtExample.Multiline = true;
        _txtExample.Name = "_txtExample";
        _txtExample.ScrollBars = ScrollBars.Vertical;
        _txtExample.Size = new Size(356, 70);
        _txtExample.TabIndex = 2;

        // _chkLearned
        _chkLearned.AutoSize = true;
        _chkLearned.Location = new Point(16, 244);
        _chkLearned.Name = "_chkLearned";
        _chkLearned.Text = "Выучено";
        _chkLearned.UseVisualStyleBackColor = true;
        _chkLearned.TabIndex = 3;

        // _btnSave
        _btnSave.Location = new Point(206, 276);
        _btnSave.Name = "_btnSave";
        _btnSave.Size = new Size(80, 30);
        _btnSave.TabIndex = 4;
        _btnSave.Text = "Сохранить";
        _btnSave.UseVisualStyleBackColor = true;
        _btnSave.Click += BtnSave_Click;

        // _btnCancel
        _btnCancel.DialogResult = DialogResult.Cancel;
        _btnCancel.Location = new Point(292, 276);
        _btnCancel.Name = "_btnCancel";
        _btnCancel.Size = new Size(80, 30);
        _btnCancel.TabIndex = 5;
        _btnCancel.Text = "Отмена";
        _btnCancel.UseVisualStyleBackColor = true;

        // WordEditForm
        AcceptButton = _btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _btnCancel;
        ClientSize = new Size(390, 322);
        Controls.Add(_btnCancel);
        Controls.Add(_btnSave);
        Controls.Add(_chkLearned);
        Controls.Add(_txtExample);
        Controls.Add(_lblExample);
        Controls.Add(_txtTranslation);
        Controls.Add(_lblTranslation);
        Controls.Add(_txtForeignWord);
        Controls.Add(_lblForeignWord);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "WordEditForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Слово";

        ResumeLayout(false);
        PerformLayout();
    }
}
