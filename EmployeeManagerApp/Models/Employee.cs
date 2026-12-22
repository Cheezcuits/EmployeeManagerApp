using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Salary), "Salary cannot be negative.");
            }
            return Salary * 0.10m; // 10% of the salary as bonus
        }
    }
}