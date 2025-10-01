using WordBuddy.Models;

namespace WordBuddy.Services;

public interface IWordService
{
    Task<Word> AddWordAsync(string word);
    Task<List<Word>> GetAllWordsAsync();
    Task<Word?> GetWordByIdAsync(int id);
    Task<bool> DeleteWordAsync(int id);
}
