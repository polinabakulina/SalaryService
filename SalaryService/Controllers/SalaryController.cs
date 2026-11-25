using Microsoft.AspNetCore.Mvc;
using SalaryService.Models;
using SalaryService.Services;

namespace SalaryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaryController : ControllerBase
    {
        private readonly SalaryCalculator _calculator = new SalaryCalculator();

        // Временное хранилище для GET-запроса (вместо БД)
        private static List<SalaryResponse> _history = new List<SalaryResponse>();

        // GET: api/salary/history
        [HttpGet("history")]
        public ActionResult<IEnumerable<SalaryResponse>> GetHistory()
        {
            return Ok(_history);
        }

        // POST: api/salary/calculate
        [HttpPost("calculate")]
        public ActionResult<SalaryResponse> Calculate([FromBody] SalaryRequest request)
        {
            // 1. Премия
            decimal bonus = _calculator.CalculateBonus(request.BaseSalary, request.KpiScore, request.ExperienceCoef, request.DepartmentCoef);

            // 2. Доход до налога
            decimal gross = request.BaseSalary + bonus;

            // 3. НДФЛ
            decimal ndfl = _calculator.CalculateNdfl(gross, request.Children, request.CumulativeIncome);

            // 4. На руки
            decimal net = gross - ndfl;

            // 5. Накопленный доход
            decimal cumulative = request.CumulativeIncome + gross;

            var response = new SalaryResponse
            {
                Bonus = Math.Round(bonus, 2),
                Gross = Math.Round(gross, 2),
                Ndfl = ndfl,
                Net = Math.Round(net, 2),
                Cumulative = Math.Round(cumulative, 2),
                Reason = request.Children > 0 ? "Применен вычет на детей" : "Вычет не применен"
            };

            _history.Add(response);
            return Ok(response);
        }
    }
}