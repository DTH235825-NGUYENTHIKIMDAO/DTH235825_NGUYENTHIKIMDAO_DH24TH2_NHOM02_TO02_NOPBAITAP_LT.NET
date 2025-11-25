using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Employee
    {
        // Các thành phần dữ liệu
        private int id;
        private string name;
        private int yearOfBirth;
        private double salaryLevel;
        private static double basicSalary; // Lương cơ bản dùng chung cho tất cả nhân viên

        // Phương thức lấy ID
        public int GetId()
        {
            return id;
        }

        // Phương thức lấy tên
        public string GetName()
        {
            return name;
        }

        // Phương thức lấy năm sinh
        public int GetYearOfBirth()
        {
            return yearOfBirth;
        }

        // Phương thức tính thu nhập
        public double GetIncome()
        {
            return salaryLevel * basicSalary;
        }

        // Phương thức nhập thông tin nhân viên
        public void Input()
        {
            Console.Write("Nhập ID nhân viên: ");
            id = int.Parse(Console.ReadLine());

            Console.Write("Nhập tên nhân viên: ");
            name = Console.ReadLine();

            Console.Write("Nhập năm sinh nhân viên: ");
            yearOfBirth = int.Parse(Console.ReadLine());

            Console.Write("Nhập bậc lương: ");
            salaryLevel = double.Parse(Console.ReadLine());
        }

        // Phương thức hiển thị thông tin nhân viên
        public void Display()
        {
            Console.WriteLine("ID: {0}", id);
            Console.WriteLine("Tên: {0}", name);
            Console.WriteLine("Năm sinh: {0}", yearOfBirth);
            Console.WriteLine("Bậc lương: {0}", salaryLevel);
            Console.WriteLine("Lương cơ bản: {0}", basicSalary);
            Console.WriteLine("Thu nhập: {0}", GetIncome());
            Console.WriteLine("-----------------------------");
        }

        // Phương thức thiết lập bậc lương
        public void SetSalaryLevel(double level)
        {
            salaryLevel = level;
        }

        // Phương thức thiết lập lương cơ bản (dùng static)
        public static void SetBasicSalary(double salary)
        {
            basicSalary = salary;
        }
    }
}
