using System.Text.Json;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace AIDatabaseAssistant.Services
{
    public class LlmService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly string _baseUrl;
        private readonly string _model;
        public LlmService(IConfiguration config)
        {
            _baseUrl = config["Ollama:BaseUrl"];
            _model = config["Ollama:Model"];
        }

        public async Task<string> GenerateSqlAsync(string question, string schema)
        {
            var payload = new
            {
                model = _model,
                messages = new[]
             {
                new { role = "system", content = "You are a SQL Server expert. Reply with valid SQL only." },
                new { role = "user", content = question }
            },
                temperature = 0.0
            };

            var response = await _httpClient.PostAsJsonAsync(_baseUrl, payload);
            var json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
                throw new Exception($"LLM error: {response.StatusCode} - {json}");

            using var doc = JsonDocument.Parse(json);
            var content = doc.RootElement
                 .GetProperty("choices")[0]
                 .GetProperty("message")
                 .GetProperty("content")
                 .GetString() ?? "";

            // 🧹 Clean up Markdown fences and whitespace
            content = Regex.Replace(content, @"^```[a-zA-Z]*\s*|\s*```$", "", RegexOptions.Multiline).Trim();

            return content;

        }
    }
}
