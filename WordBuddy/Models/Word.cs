using System.ComponentModel.DataAnnotations;

namespace WordBuddy.Models;

public class Word
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string OriginalWord { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Article { get; set; }

    [Required]
    [MaxLength(200)]
    public string Translation { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string ExampleSentence { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Language { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AddWordRequest
{
    [Required]
    public string Word { get; set; } = string.Empty;
}

public class WordAnalysisResult
{
    public string OriginalWord { get; set; } = string.Empty;
    public string? Article { get; set; }
    public string Translation { get; set; } = string.Empty;
    public string ExampleSentence { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
}