using System.Text;
using System.Text.Json;
using WordBuddy.Models;

namespace WordBuddy.Services;

public class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _apiKey;

    public OpenAIService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _apiKey = configuration["Gemini:ApiKey"] ?? throw new Exception("Gemini API Key not found");
    }

    public async Task<WordAnalysisResult> AnalyzeWordAsync(string word)
    {
        var prompt = $@"Analyze this word: '{word}'

Please respond with ONLY valid JSON in this format:
{{
    ""originalWord"": ""{word}"",
    ""language"": ""German/English/Spanish..."",
    ""article"": ""der/die/das/a/an/the or null"",
    ""translation"": ""Turkish translation"",
    ""exampleSentence"": ""a natural B1-B2 level example sentence using this word""
}}";

        var requestBody = new
        {
            contents = new[]
            {
            new { parts = new[] { new { text = prompt } } }
        },
            generationConfig = new
            {
                temperature = 0.7,
                maxOutputTokens = 1000   // output token limit düşürüldü
            }
        };

        var jsonContent = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash-lite:generateContent?key={_apiKey}",
            content);

        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Gemini API error: {response.StatusCode} - {responseContent}");

        var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseContent);

        // Tüm candidates ve parts içinden dolu bir text ara
        var assistantMessage = geminiResponse?.candidates?
            .SelectMany(c => c.content?.parts ?? Array.Empty<Part>())
            .Select(p => p.text)
            .FirstOrDefault(t => !string.IsNullOrWhiteSpace(t));

        if (string.IsNullOrWhiteSpace(assistantMessage))
        {
            // fallback: raw response döndür
            throw new Exception($"Empty response from Gemini. Raw: {responseContent}");
        }

        // JSON çevresindeki ```json işaretlerini temizle
        assistantMessage = assistantMessage.Trim();
        if (assistantMessage.StartsWith("```json"))
            assistantMessage = assistantMessage.Replace("```json", "").Replace("```", "").Trim();

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        WordAnalysisResult result;

        try
        {
            result = JsonSerializer.Deserialize<WordAnalysisResult>(assistantMessage, options);
        }
        catch
        {
            // parsing başarısızsa raw JSON logla
            throw new Exception($"Failed to parse Gemini response. Raw: {assistantMessage}");
        }

        if (result == null)
            throw new Exception($"Parsed result is null. Raw: {assistantMessage}");

        return result;
    }


    private class GeminiResponse
    {
        public Candidate[]? candidates { get; set; }
    }

    private class Candidate
    {
        public Content? content { get; set; }
    }

    private class Content
    {
        public Part[]? parts { get; set; }
    }

    private class Part
    {
        public string? text { get; set; }
    }
}
