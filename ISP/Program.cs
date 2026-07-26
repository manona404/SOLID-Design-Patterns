using ISP.Before;
using ISP.After;
namespace ISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = After.Repository.LoadEmployees();

            foreach (var employee in employees)
            {
                Console.WriteLine(employee.PrintSalarySlip());
                Console.WriteLine();
            }

            var employees02 = Before.Repository.LoadEmployees();

            foreach (var employee in employees02)
            {
                Console.WriteLine(employee.PrintSalarySlip());
                Console.WriteLine();
            }
        }
    }
}
