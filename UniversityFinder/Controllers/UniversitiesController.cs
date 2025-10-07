using Microsoft.AspNetCore.Mvc;
using UniversityFinder.Models;
using UniversityFinder.Services;

namespace UniversityFinder.Controllers
{
    public class UniversityController : Controller
    {
        private readonly IUniversityApiService _universityService;
        private readonly IAIChatService _aiService;

        public UniversityController(IUniversityApiService universityService, IAIChatService aiService)
        {
            _universityService = universityService;
            _aiService = aiService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var university = await _universityService.GetUniversityDetailsAsync(id);
            if (university == null)
            {
                return NotFound();
            }
            return View(university);
        }

        [HttpPost]
        public async Task<JsonResult> GetExpenseAnalysis(int universityId)
        {
            try
            {
                var university = await _universityService.GetUniversityDetailsAsync(universityId);
                if (university == null)
                {
                    return Json(new { error = "University not found" });
                }

                var analysis = await _aiService.GetUniversityExpenseAnalysisAsync(university);
                return Json(new { analysis });
            }
            catch (Exception ex)
            {
                return Json(new { error = $"An error occurred: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<JsonResult> AskQuestion(int universityId, string question)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(question))
                {
                    return Json(new { error = "Please enter a question" });
                }

                var university = await _universityService.GetUniversityDetailsAsync(universityId);
                if (university == null)
                {
                    return Json(new { error = "University not found" });
                }

                var answer = await _aiService.AnswerQuestionAsync(question, university);
                return Json(new { answer });
            }
            catch (Exception ex)
            {
                return Json(new { error = $"An error occurred: {ex.Message}" });
            }
        }
    }
}