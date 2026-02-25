using System.ComponentModel.DataAnnotations;

namespace Lab1_SportsLeague.Models
{
    public class Team
    {
        public int Id { get; set; }

        [Display(Name = "Назва команди")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Місто")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Тренер")]
        public string Coach { get; set; } = string.Empty;

        [Display(Name = "Рік заснування")]
        public int FoundationYear { get; set; }

        [Display(Name = "Ліга")]
        public string League { get; set; } = string.Empty;

        public List<Contract> Contracts { get; set; } = new List<Contract>();
    }
}