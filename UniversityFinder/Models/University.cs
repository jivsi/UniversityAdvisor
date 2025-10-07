using System.ComponentModel.DataAnnotations;

namespace UniversityFinder.Models
{
    public class University
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        public List<string> Programs { get; set; } = new List<string>();

        [Range(0, double.MaxValue)]
        public decimal TuitionFee { get; set; }

        [Range(0, double.MaxValue)]
        public decimal EstimatedLivingCost { get; set; }

        [Url]
        [Display(Name = "Website")]
        public string Website { get; set; } = string.Empty;

        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Last Updated")]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}