namespace WordDiary.Models;

public class WordCard
{
    public int Id { get; set; }
    public string ForeignWord { get; set; } = string.Empty;
    public string Translation { get; set; } = string.Empty;
    public string? Example { get; set; }
    public bool IsLearned { get; set; }
}
