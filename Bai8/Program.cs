using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;


            // Nhập phương trình từ bàn phím
            Console.WriteLine("Nhập phương trình bậc 2:");
            Console.Write("Hệ số a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Hệ số b: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Hệ số c: ");
            int c = int.Parse(Console.ReadLine());

            PhuongTrinhBac2 pt2 = new PhuongTrinhBac2(a, b, c);
            Console.WriteLine("Kết quả phương trình vừa nhập:");
            pt2.HienThi();

            Console.WriteLine("Nhấn phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }
    }
}
