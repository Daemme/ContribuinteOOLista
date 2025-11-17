using ContribuinteOOLista.Entities;
using System.Globalization;

namespace ContribuinteOOLista
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Quantos contribuintes você vai digitar? ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine();

            List<TaxPayer> TaxPayerList = new List<TaxPayer>();

            for(int i = 1; i <= n; i++)
            {
                TaxPayer Contributor = new TaxPayer();
                Console.WriteLine($"Digite os dados do {i}o contribuinte:");
                Console.Write("Renda anual com salário: ");
                Contributor.SalaryIncome = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Renda anual com prestação de serviços: ");
                Contributor.ServicesIncome = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Renda anual com ganho de capital: ");
                Contributor.CapitalIncome = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Gastos médicos: ");
                Contributor.HealthSpending = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.Write("Gastos Educacionais: ");
                Contributor.EducationSpending = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                TaxPayerList.Add(Contributor);
                Console.WriteLine();
            }

            foreach (TaxPayer payer in TaxPayerList) 
            {
                int i = 1;
                Console.WriteLine($"Resumo do {i}o contribuinte: ");
                Console.WriteLine($"Imposto bruto total: {payer.GrossTax().ToString("F2", CultureInfo.InvariantCulture)}");
                Console.WriteLine($"Abatimento: {payer.TaxRebate().ToString("F2", CultureInfo.InvariantCulture)}");
                Console.WriteLine($"Imposto devido: {payer.NetTax().ToString("F2", CultureInfo.InvariantCulture)}");
                i++;
                Console.WriteLine();
            }
        }
    }
}