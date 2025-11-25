using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class PhuongTrinhBac2
    {
        // Thuộc tính (hệ số a, b, c)
        private int soa;
        private int sob;
        private int soc;

        // Property
        public int Soa
        {
            get { return soa; }
            set { soa = value; }
        }

        public int Sob
        {
            get { return sob; }
            set { sob = value; }
        }

        public int Soc
        {
            get { return soc; }
            set { soc = value; }
        }

        // Phương thức khởi tạo không tham số
        public PhuongTrinhBac2()
        {
            soa = 1;
            sob = 0;
            soc = 0;
        }

        // Phương thức khởi tạo 3 tham số
        public PhuongTrinhBac2(int a, int b, int c)
        {
            soa = a;
            sob = b;
            soc = c;
        }

        // Phương thức tính nghiệm
        public void TinhNghiem(out double x1, out double x2, out string kq)
        {
            if (soa == 0)
            {
                if (sob == 0)
                {
                    kq = (soc == 0) ? "Phương trình có vô số nghiệm" : "Phương trình vô nghiệm";
                    x1 = x2 = double.NaN;
                }
                else
                {
                    // Phương trình bậc nhất bx + c = 0
                    x1 = x2 = -((double)soc / sob);
                    kq = "Phương trình bậc nhất có nghiệm";
                }
            }
            else
            {
                double delta = sob * sob - 4 * soa * soc;
                if (delta < 0)
                {
                    kq = "Phương trình vô nghiệm";
                    x1 = x2 = double.NaN;
                }
                else if (delta == 0)
                {
                    x1 = x2 = -sob / (2.0 * soa);
                    kq = "Phương trình có nghiệm kép";
                }
                else
                {
                    x1 = (-sob + Math.Sqrt(delta)) / (2.0 * soa);
                    x2 = (-sob - Math.Sqrt(delta)) / (2.0 * soa);
                    kq = "Phương trình có 2 nghiệm phân biệt";
                }
            }
        }

        // Phương thức hiển thị kết quả
        public void HienThi()
        {
            Console.WriteLine("Phương trình: {0}x^2 + {1}x + {2} = 0", soa, sob, soc);
            TinhNghiem(out double x1, out double x2, out string kq);
            Console.WriteLine(kq);
            if (!double.IsNaN(x1)) Console.WriteLine("Nghiệm x1 = {0}", x1);
            if (!double.IsNaN(x2) && x2 != x1) Console.WriteLine("Nghiệm x2 = {0}", x2);
            Console.WriteLine("--------------------------");
        }
    }
}
