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

Please provide the following information in JSON format:
{{
    ""originalWord"": ""{word}"",
    ""language"": ""the language (e.g., German, English, Spanish)"",
    ""article"": ""the article if applicable (der/die/das for German, a/an/the for English, or null)"",
    ""translation"": ""Turkish translation"",
    ""exampleSentence"": ""a natural B1-B2 level example sentence using this word""
}}

Important:
- Detect the language automatically
- For German nouns, include the appropriate article (der/die/das)
- For English, include article only if it's a noun (a/an/the)
- Translation must be in Turkish
- Example sentence should be natural and practical
- Return ONLY valid JSON, no extra text";

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.7,
                maxOutputTokens = 300
            }
        };

        var jsonContent = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(
            $"https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent?key={_apiKey}",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Gemini API error: {response.StatusCode} - {errorContent}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var geminiResponse = JsonSerializer.Deserialize<GeminiResponse>(responseContent);

        var assistantMessage = geminiResponse?.candidates?[0]?.content?.parts?[0]?.text;
        if (string.IsNullOrEmpty(assistantMessage))
        {
            throw new Exception("Empty response from Gemini");
        }

        // Clean JSON if needed (sometimes API adds markdown code blocks)
        assistantMessage = assistantMessage.Trim();
        if (assistantMessage.StartsWith("```json"))
        {
            assistantMessage = assistantMessage.Replace("```json", "").Replace("```", "").Trim();
        }

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var result = JsonSerializer.Deserialize<WordAnalysisResult>(assistantMessage, options);

        if (result == null)
        {
            throw new Exception("Failed to parse Gemini response");
        }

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