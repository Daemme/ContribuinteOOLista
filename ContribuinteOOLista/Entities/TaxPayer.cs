using System;

namespace ContribuinteOOLista.Entities
{
    internal class TaxPayer
    {

        public double SalaryIncome { get; set; }
        public double ServicesIncome { get; set; }
        public double CapitalIncome { get; set; }
        public double HealthSpending { get; set; }
        public double EducationSpending { get; set; }

        public TaxPayer() { }

        public double SalaryTax()
        {
            double MensalIncomeSalary = SalaryIncome / 12.00;

            if(MensalIncomeSalary < 3000)
            {
                return SalaryIncome * 0.00;
            }
            else if(MensalIncomeSalary < 5000 && MensalIncomeSalary >= 3000)
            {
                return SalaryIncome * 0.1;
            }
            else
            {
                return SalaryIncome * 0.2;
            }
        }

        public double ServicesTax()
        {
            return ServicesIncome * 0.15;
        }

        public double CapitalTax()
        {
            return CapitalIncome * 0.2;
        }

        public double GrossTax()
        {
            return SalaryTax() + ServicesTax() + CapitalTax();
        }

        public double TaxRebate()
        {
            double MaximumTaxRebate = GrossTax() * 0.3;
            if((HealthSpending + EducationSpending) < MaximumTaxRebate) 
            { 
                return HealthSpending + EducationSpending; 
            } 
            else
            {
                return MaximumTaxRebate;
            }
        }

        public double NetTax()
        {
            return GrossTax() - TaxRebate();
        }
    }
}
