namespace UniversityFinder.Models
{
    public class SearchQuery
    {
        public string Profession { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal? MaxTuition { get; set; }
    }
}