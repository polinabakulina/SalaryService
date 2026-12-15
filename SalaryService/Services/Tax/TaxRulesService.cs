
using System.Net.Http.Json;
using SalaryService.Models.Tax;

namespace SalaryService.Services.Tax
{
    public class TaxRulesService
    {
        private readonly HttpClient _httpClient;

        public TaxRulesService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TaxRules> GetTaxRulesAsync(int year)
        {
            var rules = await _httpClient.GetFromJsonAsync<TaxRules>(
                $"api/v1/tax-tables/russia/{year}");

            if (rules == null || rules.Sections == null)
            {
                throw new InvalidOperationException(
                    "Не удалось получить налоговый справочник CalcBloc.");
            }

            var incomeTax = rules.Sections.FirstOrDefault(
                section => section.Id == "income-tax");

            if (incomeTax == null || incomeTax.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    $"В справочнике отсутствует шкала НДФЛ за {year} год.");
            }

            return new TaxRules
            {
                Sections = new List<TaxSection> { incomeTax }
            };
        }
    }
}
