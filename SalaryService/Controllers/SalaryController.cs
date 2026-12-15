
using Microsoft.AspNetCore.Mvc;
using SalaryService.Models;
using SalaryService.Services;
using SalaryService.Services.Tax;

namespace SalaryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaryController : ControllerBase
    {
        private readonly SalaryCalculator _calculator;
        private readonly TaxRulesService _taxRulesService;

        private static readonly List<SalaryResponse> _history = new();

        public SalaryController(
            SalaryCalculator calculator,
            TaxRulesService taxRulesService)
        {
            _calculator = calculator;
            _taxRulesService = taxRulesService;
        }

        [HttpGet("history")]
        public ActionResult<IEnumerable<SalaryResponse>> GetHistory()
        {
            return Ok(_history);
        }

        // Получение налоговых ставок из внешнего справочника.
        [HttpGet("tax-rates")]
        public async Task<IActionResult> GetTaxRates(
            [FromQuery] int year = 2026)
        {
            var rules = await _taxRulesService.GetTaxRulesAsync(year);

            var incomeTax = rules.Sections.First(
                section => section.Id == "income-tax");

            return Ok(new
            {
                Year = year,
                Source = "CalcBloc",
                Attribution = "Data by CalcBloc (calcbloc.com)",
                Rates = incomeTax.Rows
            });
        }

        [HttpPost("calculate")]
        public async Task<ActionResult<SalaryResponse>> Calculate(
            [FromBody] SalaryRequest request)
        {
            // Получаем актуальную шкалу НДФЛ из CalcBloc.
            var rules = await _taxRulesService.GetTaxRulesAsync(2026);

            var incomeTax = rules.Sections.First(
                section => section.Id == "income-tax");

            decimal bonus = _calculator.CalculateBonus(
                request.BaseSalary,
                request.KpiScore,
                request.ExperienceCoef,
                request.DepartmentCoef);

            decimal gross = request.BaseSalary + bonus;

            decimal ndfl = _calculator.CalculateNdfl(
                gross,
                request.CumulativeIncome,
                incomeTax.Rows);

            decimal net = gross - ndfl;

            decimal cumulative = request.CumulativeIncome + gross;

            var response = new SalaryResponse
            {
                Bonus = Math.Round(bonus, 2),
                Gross = Math.Round(gross, 2),
                Ndfl = ndfl,
                Net = Math.Round(net, 2),
                Cumulative = Math.Round(cumulative, 2),
                Reason = "НДФЛ рассчитан по ставкам CalcBloc. Детские вычеты не применялись."
            };

            _history.Add(response);

            return Ok(response);
        }
    }
}
