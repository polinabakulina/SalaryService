namespace SalaryService.Services
{
    public class SalaryCalculator
    {
        public decimal CalculateBonus(decimal baseSalary, decimal kpi, decimal expCoef, decimal depCoef)
        {
            return baseSalary * kpi * expCoef * depCoef;
        }

        public decimal CalculateNdfl(decimal gross, int children, decimal cumulativeIncome)
        {
            // 1. Считаем налог с начала года (включая текущий месяц)
            decimal totalIncome = cumulativeIncome + gross;
            decimal deduction = totalIncome <= 350000 ? children * 1400 : 0;
            decimal taxableTotal = totalIncome - deduction;
            decimal totalTax = CalculateTaxByBrackets(taxableTotal);

            // 2. Считаем налог, который уже удержали с начала года (без текущего месяца)
            decimal prevDeduction = cumulativeIncome <= 350000 ? children * 1400 : 0;
            decimal taxablePrev = cumulativeIncome - prevDeduction;
            decimal prevTax = CalculateTaxByBrackets(taxablePrev);

            // 3. Налог за текущий месяц = Общий налог - Налог за прошлые месяцы
            decimal currentMonthTax = totalTax - prevTax;

            return Math.Round(currentMonthTax, 2);
        }

        // Вспомогательный метод для расчета налога по ступеням
        private decimal CalculateTaxByBrackets(decimal taxableIncome)
        {
            decimal tax = 0;
            if (taxableIncome <= 2400000)
                tax = taxableIncome * 0.13m;
            else if (taxableIncome <= 5000000)
                tax = 2400000 * 0.13m + (taxableIncome - 2400000) * 0.15m;
            else if (taxableIncome <= 20000000)
                tax = 2400000 * 0.13m + 2600000 * 0.15m + (taxableIncome - 5000000) * 0.18m;
            else
                tax = 2400000 * 0.13m + 2600000 * 0.15m + 15000000 * 0.18m + (taxableIncome - 20000000) * 0.20m;

            return tax;
        }
    }
}