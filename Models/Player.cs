using System.ComponentModel.DataAnnotations;

namespace Lab1_SportsLeague.Models
{
    public class Player
    {
        public int Id { get; set; }

        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Рік народження")]
        public int BirthYear { get; set; }

        [Display(Name = "Позиція")]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Номер")]
        public int Number { get; set; }


        public string FullName => $"{LastName} {FirstName}";
        public List<Contract> Contracts { get; set; } = new List<Contract>();
    }
}