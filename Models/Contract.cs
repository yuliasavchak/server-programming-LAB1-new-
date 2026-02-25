using System.ComponentModel.DataAnnotations;

namespace Lab1_SportsLeague.Models
{
    public class Contract
    {
        public int Id { get; set; }

        [Display(Name = "Команда")]
        public int TeamId { get; set; }
        public Team? Team { get; set; }

        [Display(Name = "Гравець")]
        public int PlayerId { get; set; }
        public Player? Player { get; set; }

        [Display(Name = "Сезон (Період)")]
        public string Season { get; set; }

        [Display(Name = "Зарплата ($)")]
        public decimal Salary { get; set; }
    }
}