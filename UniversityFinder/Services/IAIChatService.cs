using UniversityFinder.Models;

namespace UniversityFinder.Services
{
    public interface IAIChatService
    {
        Task<string> GetUniversityExpenseAnalysisAsync(University university);
        Task<string> AnswerQuestionAsync(string question, University university);
    }
}