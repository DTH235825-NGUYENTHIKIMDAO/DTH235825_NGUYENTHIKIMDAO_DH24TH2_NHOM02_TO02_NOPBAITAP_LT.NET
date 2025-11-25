using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Tam giác nhập từ người dùng
            Console.WriteLine("Nhập 3 cạnh của tam giác:");
            Console.Write("Cạnh a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Cạnh b: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Cạnh c: ");
            int c = int.Parse(Console.ReadLine());

            TamGiac tg2 = new TamGiac(a, b, c);
            Console.WriteLine("Tam giác nhập từ bàn phím:");
            tg2.HienThi();

        }
    }
}
