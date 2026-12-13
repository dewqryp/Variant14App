using WordDiary.Models;

namespace WordDiary.Controls;

public class WordCardEventArgs : EventArgs
{
    public WordCard Card { get; }

    public WordCardEventArgs(WordCard card) => Card = card;
}

/// <summary>
/// Карточка одного слова. Отображает данные сущности и поднимает события
/// для главной формы; сама с базой данных не работает.
/// </summary>
public class WordCardControl : UserControl
{
    private Label _wordLabel = null!;
    private Label _translationLabel = null!;
    private Label _exampleLabel = null!;
    private CheckBox _learnedCheckBox = null!;
    private Button _editButton = null!;
    private Button _deleteButton = null!;

    private bool _isBinding;

    public WordCard? Card { get; private set; }

    public event EventHandler<WordCardEventArgs>? EditRequested;
    public event EventHandler<WordCardEventArgs>? DeleteRequested;
    public event EventHandler<WordCardEventArgs>? LearnedChanged;

    public WordCardControl()
    {
        InitializeComponent();
    }

    /// <summary>Привязывает карточку к сущности и заполняет элементы управления.</summary>
    public void Bind(WordCard card)
    {
        Card = card;

        _isBinding = true;
        try
        {
            _wordLabel.Text = card.ForeignWord;
            _translationLabel.Text = card.Translation;
            _exampleLabel.Text = string.IsNullOrWhiteSpace(card.Example) ? "—" : card.Example;
            _learnedCheckBox.Checked = card.IsLearned;
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void InitializeComponent()
    {
        _wordLabel = new Label();
        _translationLabel = new Label();
        _exampleLabel = new Label();
        _learnedCheckBox = new CheckBox();
        _editButton = new Button();
        _deleteButton = new Button();

        SuspendLayout();

        // _wordLabel
        _wordLabel.AutoSize = true;
        _wordLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _wordLabel.Location = new Point(12, 10);
        _wordLabel.MaximumSize = new Size(300, 0);
        _wordLabel.Name = "_wordLabel";

        // _translationLabel
        _translationLabel.AutoEllipsis = true;
        _translationLabel.Font = new Font("Segoe UI", 10F);
        _translationLabel.Location = new Point(12, 42);
        _translationLabel.Size = new Size(300, 24);
        _translationLabel.Name = "_translationLabel";

        // _exampleLabel
        _exampleLabel.AutoEllipsis = true;
        _exampleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        _exampleLabel.ForeColor = Color.DimGray;
        _exampleLabel.Location = new Point(12, 70);
        _exampleLabel.Size = new Size(300, 36);
        _exampleLabel.Name = "_exampleLabel";

        // _learnedCheckBox
        _learnedCheckBox.AutoSize = true;
        _learnedCheckBox.Location = new Point(12, 118);
        _learnedCheckBox.Name = "_learnedCheckBox";
        _learnedCheckBox.Text = "Выучено";
        _learnedCheckBox.UseVisualStyleBackColor = true;
        _learnedCheckBox.CheckedChanged += LearnedCheckBox_CheckedChanged;

        // _editButton
        _editButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _editButton.Location = new Point(158, 114);
        _editButton.Name = "_editButton";
        _editButton.Size = new Size(75, 27);
        _editButton.Text = "Изменить";
        _editButton.UseVisualStyleBackColor = true;
        _editButton.Click += EditButton_Click;

        // _deleteButton
        _deleteButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _deleteButton.Location = new Point(239, 114);
        _deleteButton.Name = "_deleteButton";
        _deleteButton.Size = new Size(75, 27);
        _deleteButton.Text = "Удалить";
        _deleteButton.UseVisualStyleBackColor = true;
        _deleteButton.Click += DeleteButton_Click;

        // WordCardControl
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(_deleteButton);
        Controls.Add(_editButton);
        Controls.Add(_learnedCheckBox);
        Controls.Add(_exampleLabel);
        Controls.Add(_translationLabel);
        Controls.Add(_wordLabel);
        Margin = new Padding(8);
        Name = "WordCardControl";
        Size = new Size(326, 152);

        ResumeLayout(false);
        PerformLayout();
    }

    private void EditButton_Click(object? sender, EventArgs e)
    {
        if (Card is not null)
        {
            EditRequested?.Invoke(this, new WordCardEventArgs(Card));
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (Card is not null)
        {
            DeleteRequested?.Invoke(this, new WordCardEventArgs(Card));
        }
    }

    private void LearnedCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isBinding || Card is null)
        {
            return;
        }

        Card.IsLearned = _learnedCheckBox.Checked;
        LearnedChanged?.Invoke(this, new WordCardEventArgs(Card));
    }
}
