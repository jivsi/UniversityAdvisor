using System.Text.Json;
using UniversityFinder.Models;

namespace UniversityFinder.Services
{
    public class UniversityApiService : IUniversityApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public UniversityApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<List<University>> SearchUniversitiesAsync(string program, string country = null)
        {
            try
            {
                var apiUrl = $"http://universities.hipolabs.com/search?name={System.Net.WebUtility.UrlEncode(program)}";

                if (!string.IsNullOrEmpty(country))
                    apiUrl += $"&country={System.Net.WebUtility.UrlEncode(country)}";

                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var apiUniversities = JsonSerializer.Deserialize<List<ApiUniversity>>(content);

                    // Convert API response to our University model
                    return apiUniversities?.Select(apiUni => new University
                    {
                        Id = GenerateUniversityId(apiUni.Name, apiUni.Country),
                        Name = apiUni.Name,
                        Location = apiUni.StateProvince ?? apiUni.Country,
                        Country = apiUni.Country,
                        Programs = new List<string> { program },
                        TuitionFee = GenerateRandomTuition(),
                        EstimatedLivingCost = GenerateRandomLivingCost(),
                        Website = apiUni.WebPages?.FirstOrDefault() ?? string.Empty,
                        Description = $"University located in {apiUni.Country}",
                        LastUpdated = DateTime.UtcNow
                    }).ToList() ?? new List<University>();
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                Console.WriteLine($"Error searching universities: {ex.Message}");
            }

            return new List<University>();
        }

        public async Task<University> GetUniversityDetailsAsync(int universityId)
        {
            // For now, return a mock university since the free API doesn't provide details by ID
            // In a real app, you'd use a different API or database lookup
            return await Task.FromResult(new University
            {
                Id = universityId,
                Name = "University Details",
                Location = "Sample Location",
                Country = "Sample Country",
                Programs = new List<string> { "Computer Science", "Engineering", "Business" },
                TuitionFee = 15000,
                EstimatedLivingCost = 1200,
                Website = "https://example.edu",
                Description = "This is a detailed description of the university."
            });
        }

        private int GenerateUniversityId(string name, string country)
        {
            return Math.Abs((name + country).GetHashCode());
        }

        private decimal GenerateRandomTuition()
        {
            var random = new Random();
            return random.Next(5000, 40000);
        }

        private decimal GenerateRandomLivingCost()
        {
            var random = new Random();
            return random.Next(800, 2500);
        }

        // Helper class to deserialize API response
        private class ApiUniversity
        {
            public string Name { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
            public string? StateProvince { get; set; }
            public List<string>? WebPages { get; set; }
        }
    }
}