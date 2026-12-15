
using SalaryService.Models.Tax;

namespace SalaryService.Services
{
    public class SalaryCalculator
    {
        public decimal CalculateBonus(
            decimal baseSalary,
            decimal kpi,
            decimal expCoef,
            decimal depCoef)
        {
            return baseSalary * kpi * expCoef * depCoef;
        }

        public decimal CalculateNdfl(
            decimal gross,
            decimal cumulativeIncome,
            List<TaxBracket> brackets)
        {
            if (gross < 0 || cumulativeIncome < 0)
            {
                throw new ArgumentException(
                    "Доход и накопленный доход не могут быть отрицательными.");
            }

            if (brackets == null || brackets.Count == 0)
            {
                throw new ArgumentException(
                    "Не передана шкала налоговых ставок.");
            }

            // Проверяем корректность налоговых ступеней.
            var orderedBrackets = brackets
                .OrderBy(x => x.From)
                .ToList();

            foreach (var bracket in orderedBrackets)
            {
                if (bracket.From < 0 ||
                    bracket.Rate < 0 ||
                    bracket.Rate > 1 ||
                    (bracket.To.HasValue &&
                     bracket.To.Value <= bracket.From))
                {
                    throw new ArgumentException(
                        "Внешний справочник содержит некорректные налоговые ставки.");
                }
            }

            // Доход с начала года, включая текущий месяц.
            decimal totalIncome = cumulativeIncome + gross;

            // Налог со всего дохода с начала года.
            decimal totalTax = CalculateTaxByBrackets(
                totalIncome, orderedBrackets);

            // Налог с дохода до текущего месяца.
            decimal previousTax = CalculateTaxByBrackets(
                cumulativeIncome, orderedBrackets);

            // Налог за текущий месяц — разница.
            decimal currentMonthTax = totalTax - previousTax;

            return Math.Round(currentMonthTax, 2);
        }

        private decimal CalculateTaxByBrackets(
            decimal taxableIncome,
            List<TaxBracket> brackets)
        {
            decimal tax = 0;

            foreach (var bracket in brackets)
            {
                if (taxableIncome <= bracket.From)
                {
                    continue;
                }

                decimal upperLimit = Math.Min(
                    taxableIncome,
                    bracket.To ?? decimal.MaxValue);

                decimal taxablePart = upperLimit - bracket.From;

                if (taxablePart > 0)
                {
                    tax += taxablePart * bracket.Rate;
                }
            }

            return tax;
        }
    }
}
