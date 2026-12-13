using WordDiary.Models;

namespace WordDiary.Forms;

public partial class MainForm : Form
{
    private readonly Data.AppDbContext _db = new();

    public MainForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadWords();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _db.Dispose();
        base.OnFormClosed(e);
    }

    private void LoadWords()
    {
        SuspendLayout();
        try
        {
            foreach (Control control in _flowLayoutPanelWords.Controls)
            {
                control.Dispose();
            }
            _flowLayoutPanelWords.Controls.Clear();

            var words = _db.Words
                .OrderBy(w => w.IsLearned)
                .ThenBy(w => w.ForeignWord)
                .ToList();

            if (words.Count == 0)
            {
                var emptyLabel = new Label
                {
                    AutoSize = true,
                    ForeColor = Color.DimGray,
                    Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                    Margin = new Padding(12),
                    Text = "Список пуст. Нажмите «Добавить», чтобы создать первую карточку."
                };
                _flowLayoutPanelWords.Controls.Add(emptyLabel);
                return;
            }

            foreach (var word in words)
            {
                var card = new Controls.WordCardControl();
                card.Bind(word);
                card.EditRequested += Card_EditRequested;
                card.DeleteRequested += Card_DeleteRequested;
                card.LearnedChanged += Card_LearnedChanged;
                _flowLayoutPanelWords.Controls.Add(card);
            }
        }
        finally
        {
            ResumeLayout(true);
        }
    }

    private void Card_EditRequested(object? sender, Controls.WordCardEventArgs e)
    {
        using var form = new WordEditForm(e.Card);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        e.Card.ForeignWord = form.ForeignWord;
        e.Card.Translation = form.Translation;
        e.Card.Example = form.Example;
        e.Card.IsLearned = form.IsLearned;

        if (SaveChanges())
        {
            LoadWords();
        }
    }

    private void Card_DeleteRequested(object? sender, Controls.WordCardEventArgs e)
    {
        var answer = MessageBox.Show(
            this,
            $"Удалить слово «{e.Card.ForeignWord}»?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        _db.Words.Remove(e.Card);
        if (SaveChanges())
        {
            LoadWords();
        }
    }

    private void Card_LearnedChanged(object? sender, Controls.WordCardEventArgs e)
    {
        SaveChanges();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new WordEditForm();
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var card = new WordCard
        {
            ForeignWord = form.ForeignWord,
            Translation = form.Translation,
            Example = form.Example,
            IsLearned = form.IsLearned
        };

        _db.Words.Add(card);
        if (SaveChanges())
        {
            LoadWords();
        }
    }

    private bool SaveChanges()
    {
        try
        {
            _db.SaveChanges();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                this,
                $"Не удалось сохранить изменения.{Environment.NewLine}{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return false;
        }
    }
}
