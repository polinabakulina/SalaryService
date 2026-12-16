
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

        // Получение всей истории расчётов
        [HttpGet("history")]
        public ActionResult<IEnumerable<SalaryResponse>> GetHistory()
        {
            return Ok(_history);
        }

        // Получение истории расчётов конкретного сотрудника
        [HttpGet("history/{employeeId}")]
        public ActionResult<IEnumerable<SalaryResponse>> GetEmployeeHistory(
            int employeeId)
        {
            var employeeHistory = _history
                .Where(x => x.EmployeeId == employeeId)
                .OrderBy(x => x.Month)
                .ToList();

            return Ok(employeeHistory);
        }

        // Получение налоговых ставок из внешнего справочника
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

        // Расчёт заработной платы
        [HttpPost("calculate")]
        public async Task<ActionResult<SalaryResponse>> Calculate(
            [FromBody] SalaryRequest request)
        {
            // Получаем актуальную шкалу НДФЛ
            var rules = await _taxRulesService.GetTaxRulesAsync(2026);

            var incomeTax = rules.Sections.First(
                section => section.Id == "income-tax");

            // Расчёт премии
            decimal bonus = _calculator.CalculateBonus(
                request.BaseSalary,
                request.KpiScore,
                request.ExperienceCoef,
                request.DepartmentCoef);

            // Общая сумма начислений
            decimal gross = request.BaseSalary + bonus;

            // Расчёт НДФЛ
            decimal ndfl = _calculator.CalculateNdfl(
                gross,
                request.CumulativeIncome,
                incomeTax.Rows);

            // Сумма к выплате
            decimal net = gross - ndfl;

            // Накопленный доход
            decimal cumulative = request.CumulativeIncome + gross;

            // Формирование результата
            var response = new SalaryResponse
            {
                EmployeeId = request.EmployeeId,
                Month = request.Month,

                Bonus = Math.Round(bonus, 2),
                Gross = Math.Round(gross, 2),
                Ndfl = ndfl,
                Net = Math.Round(net, 2),
                Cumulative = Math.Round(cumulative, 2),

                Reason = "НДФЛ рассчитан по ставкам CalcBloc. Детские вычеты не применялись."
            };

            // Сохранение результата в истории
            _history.Add(response);

            return Ok(response);
        }
    }
}
