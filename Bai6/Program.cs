using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Nhập lương cơ bản cho nhân viên: ");
            double basic = double.Parse(Console.ReadLine());
            Employee.SetBasicSalary(basic);

            Console.Write("Nhập số lượng nhân viên: ");
            int n = int.Parse(Console.ReadLine());

            Employee[] employees = new Employee[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhập thông tin nhân viên thứ {0}:", i + 1);
                employees[i] = new Employee();
                employees[i].Input();
            }

            Console.WriteLine("\nThông tin tất cả nhân viên:");
            for (int i = 0; i < n; i++)
            {
                employees[i].Display();
            }

        }
    }
}
