
namespace SalaryService.Models.Tax
{
    // Основной ответ внешнего API
    public class TaxRules
    {
        public List<TaxSection> Sections { get; set; } = new();
    }

    // Раздел налогового справочника
    public class TaxSection
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public List<TaxBracket> Rows { get; set; } = new();
    }

    // Одна ступень налоговой шкалы
    public class TaxBracket
    {
        public decimal From { get; set; }

        public decimal? To { get; set; }

        public decimal Rate { get; set; }
    }
}
