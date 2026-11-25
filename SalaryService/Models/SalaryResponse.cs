namespace SalaryService.Models
{
    public class SalaryResponse
    {
        public decimal Bonus { get; set; }
        public decimal Gross { get; set; }
        public decimal Ndfl { get; set; }
        public decimal Net { get; set; }
        public decimal Cumulative { get; set; }
        public string Reason { get; set; }
    }
}