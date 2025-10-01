using Microsoft.EntityFrameworkCore;
using WordBuddy.Data;
using WordBuddy.Models;

namespace WordBuddy.Services;

public class WordService : IWordService
{
    private readonly ApplicationDbContext _context;
    private readonly IOpenAIService _openAIService;

    public WordService(ApplicationDbContext context, IOpenAIService openAIService)
    {
        _context = context;
        _openAIService = openAIService;
    }

    public async Task<Word> AddWordAsync(string word)
    {
        // Analyze word using AI
        var analysis = await _openAIService.AnalyzeWordAsync(word);

        // Create Word entity
        var newWord = new Word
        {
            OriginalWord = analysis.OriginalWord,
            Article = analysis.Article,
            Translation = analysis.Translation,
            ExampleSentence = analysis.ExampleSentence,
            Language = analysis.Language,
            CreatedAt = DateTime.UtcNow
        };

        _context.Words.Add(newWord);
        await _context.SaveChangesAsync();

        return newWord;
    }

    public async Task<List<Word>> GetAllWordsAsync()
    {
        return await _context.Words
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();
    }

    public async Task<Word?> GetWordByIdAsync(int id)
    {
        return await _context.Words.FindAsync(id);
    }

    public async Task<bool> DeleteWordAsync(int id)
    {
        var word = await _context.Words.FindAsync(id);
        if (word == null)
        {
            return false;
        }

        _context.Words.Remove(word);
        await _context.SaveChangesAsync();
        return true;
    }
}