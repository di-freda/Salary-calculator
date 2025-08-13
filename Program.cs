using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.1 Get Salary
            Console.WriteLine("Please Enter Annual Salary");
            float AnnualSalary = float.Parse(Console.ReadLine());

            // 1.2 Monthly Pay
            float MonthlyPay = AnnualSalary / 12;
            Console.WriteLine("Monthly pay is £" + MonthlyPay);

            // 1.3.1 Taxable pay
            float TaxablePay = MonthlyPay - (12570 / 12);

            // 1.3.2 Calculate Income Tax
            float IncomeTax = TaxablePay * 0.2f;
            Console.WriteLine("Income Tax is £" + IncomeTax);

            //1.3.3 National Insurance
            float NationalInsurance = MonthlyPay * 0.1325f;
            Console.WriteLine("National Insurance is £" + NationalInsurance);

            // 1.4 Calc Net Monthly Pay
            float NetPay = MonthlyPay - IncomeTax - NationalInsurance;
            Console.WriteLine("Net Monthly Pay is £" + NetPay);

            Console.ReadLine();
        }
    }
}
