using WordBuddy.Models;

namespace WordBuddy.Services;

public interface IOpenAIService
{
    Task<WordAnalysisResult> AnalyzeWordAsync(string word);
}
