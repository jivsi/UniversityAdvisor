using UniversityFinder.Models;

namespace UniversityFinder.Services
{
    public interface IUniversityApiService
    {
        Task<List<University>> SearchUniversitiesAsync(string program, string country = null);
        Task<University> GetUniversityDetailsAsync(int universityId);
    }
}