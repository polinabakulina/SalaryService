
namespace SalaryService.Models
{
    public class SalaryResponse
    {
        public int EmployeeId { get; set; }

        public string Month { get; set; } = string.Empty;

        public decimal Bonus { get; set; }

        public decimal Gross { get; set; }

        public decimal Ndfl { get; set; }

        public decimal Net { get; set; }

        public decimal Cumulative { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
