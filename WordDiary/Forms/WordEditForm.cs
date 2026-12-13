using WordDiary.Models;

namespace WordDiary.Forms;

public partial class WordEditForm : Form
{
    public WordEditForm(WordCard? card = null)
    {
        InitializeComponent();

        if (card is null)
        {
            Text = "Добавление слова";
            return;
        }

        Text = "Редактирование слова";
        _txtForeignWord.Text = card.ForeignWord;
        _txtTranslation.Text = card.Translation;
        _txtExample.Text = card.Example;
        _chkLearned.Checked = card.IsLearned;
    }

    public string ForeignWord => _txtForeignWord.Text.Trim();
    public string Translation => _txtTranslation.Text.Trim();
    public string? Example => string.IsNullOrWhiteSpace(_txtExample.Text) ? null : _txtExample.Text.Trim();
    public bool IsLearned => _chkLearned.Checked;

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!ValidateInput())
        {
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(ForeignWord))
        {
            MessageBox.Show(this, "Введите иностранное слово.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtForeignWord.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(Translation))
        {
            MessageBox.Show(this, "Введите перевод слова.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTranslation.Focus();
            return false;
        }

        if (ForeignWord.Length > 100)
        {
            MessageBox.Show(this, "Слово не должно быть длиннее 100 символов.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtForeignWord.Focus();
            return false;
        }

        if (Translation.Length > 200)
        {
            MessageBox.Show(this, "Перевод не должен быть длиннее 200 символов.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTranslation.Focus();
            return false;
        }

        if (Example is { Length: > 500 })
        {
            MessageBox.Show(this, "Пример фразы не должен быть длиннее 500 символов.", "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtExample.Focus();
            return false;
        }

        return true;
    }
}
