using Microsoft.AspNetCore.Mvc;
using UniversityFinder.Models;
using UniversityFinder.Services;

namespace UniversityFinder.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUniversityApiService _universityService;

        public HomeController(IUniversityApiService universityService)
        {
            _universityService = universityService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(SearchQuery query)
        {
            if (string.IsNullOrEmpty(query.Profession))
            {
                ModelState.AddModelError("Profession", "Please enter a profession to search for");
                return View("Index");
            }

            var universities = await _universityService.SearchUniversitiesAsync(query.Profession, query.Country);
            return View("SearchResults", universities);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}