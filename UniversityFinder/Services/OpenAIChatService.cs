using System.Text;
using System.Text.Json;
using UniversityFinder.Models;

namespace UniversityFinder.Services
{
    public class OpenAIChatService : IAIChatService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenAIChatService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GetUniversityExpenseAnalysisAsync(University university)
        {
            var prompt = $"""
                Analyze the expenses for studying at {university.Name} in {university.Location}, {university.Country}.
                Annual Tuition fee: ${university.TuitionFee}
                Estimated monthly living cost: ${university.EstimatedLivingCost}
                
                Provide a detailed breakdown of monthly expenses including:
                - Accommodation/Rent
                - Food and groceries
                - Transportation
                - Books and supplies
                - Personal expenses
                - Health insurance
                - Total estimated monthly cost
                - Total annual cost including tuition
                
                Make it realistic and helpful for a student planning their budget.
                """;

            return await GetAIResponse(prompt);
        }

        public async Task<string> AnswerQuestionAsync(string question, University university)
        {
            var context = $"""
                University: {university.Name}
                Location: {university.Location}, {university.Country}
                Annual Tuition: ${university.TuitionFee}
                Monthly Living Cost: ${university.EstimatedLivingCost}
                Programs Offered: {string.Join(", ", university.Programs)}
                Website: {university.Website}
                Description: {university.Description}
                """;

            var prompt = $"""
                Context: {context}
                Question: {question}
                
                Answer the question specifically about this university using the context provided.
                Be helpful and informative. If you don't have enough information to answer precisely, 
                provide general guidance and suggest contacting the university directly for specific details.
                """;

            return await GetAIResponse(prompt);
        }

        private async Task<string> GetAIResponse(string prompt)
        {
            try
            {
                var apiKey = _configuration["OpenAI:ApiKey"];

                if (string.IsNullOrEmpty(apiKey))
                {
                    return "AI service is not configured. Please add your OpenAI API key to appsettings.json.";
                }

                var request = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    max_tokens = 800,
                    temperature = 0.7
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var aiResponse = JsonSerializer.Deserialize<OpenAIResponse>(responseContent);
                    return aiResponse?.Choices?[0]?.Message?.Content ?? "No response from AI service.";
                }
                else
                {
                    return $"I'm sorry, I couldn't process your request. Error: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                return $"I'm experiencing technical difficulties. Please try again later. Error: {ex.Message}";
            }
        }
    }

    public class OpenAIResponse
    {
        public List<Choice> Choices { get; set; } = new List<Choice>();
    }

    public class Choice
    {
        public Message Message { get; set; } = new Message();
    }

    public class Message
    {
        public string Content { get; set; } = string.Empty;
    }
}