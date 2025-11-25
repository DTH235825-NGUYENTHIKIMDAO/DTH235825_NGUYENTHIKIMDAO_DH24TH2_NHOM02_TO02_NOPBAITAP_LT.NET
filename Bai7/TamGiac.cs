using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class TamGiac
    {

        // Thuộc tính
        private int canh1;
        private int canh2;
        private int canh3;
        private double chuVi;
        private double dienTich;
        private string loaiTamGiac;

        // Property
        public int Canh1
        {
            get { return canh1; }
            set { canh1 = value; }
        }
        public int Canh2
        {
            get { return canh2; }
            set { canh2 = value; }
        }
        public int Canh3
        {
            get { return canh3; }
            set { canh3 = value; }
        }
        public double ChuVi
        {
            get { return chuVi; }
        }
        public double DienTich
        {
            get { return dienTich; }
        }
        public string LoaiTamGiac
        {
            get { return loaiTamGiac; }
        }

        // Phương thức tạo không tham số
        public TamGiac()
        {
            canh1 = 2;
            canh2 = 3;
            canh3 = -5;
            XacDinhLoaiTamGiac();
            TinhChuVi();
            TinhDienTich();
        }

        // Phương thức tạo 3 tham số
        public TamGiac(int a, int b, int c)
        {
            canh1 = a;
            canh2 = b;
            canh3 = c;
            XacDinhLoaiTamGiac();
            TinhChuVi();
            TinhDienTich();
        }

        // Phương thức tính chu vi
        public void TinhChuVi()
        {
            chuVi = canh1 + canh2 + canh3;
        }

        // Phương thức tính diện tích (công thức Heron)
        public void TinhDienTich()
        {
            // Kiểm tra tam giác hợp lệ
            if (canh1 > 0 && canh2 > 0 && canh3 > 0 &&
                canh1 + canh2 > canh3 &&
                canh1 + canh3 > canh2 &&
                canh2 + canh3 > canh1)
            {
                double p = chuVi / 2.0;
                dienTich = Math.Sqrt(p * (p - canh1) * (p - canh2) * (p - canh3));
            }
            else
            {
                dienTich = 0;
            }
        }

        // Phương thức xác định loại tam giác
        private void XacDinhLoaiTamGiac()
        {
            if (canh1 <= 0 || canh2 <= 0 || canh3 <= 0 ||
                canh1 + canh2 <= canh3 ||
                canh1 + canh3 <= canh2 ||
                canh2 + canh3 <= canh1)
            {
                loaiTamGiac = "Không hợp lệ";
            }
            else if (canh1 == canh2 && canh2 == canh3)
            {
                loaiTamGiac = "Đều";
            }
            else if (canh1 == canh2 || canh1 == canh3 || canh2 == canh3)
            {
                loaiTamGiac = "Cân";
            }
            else
            {
                loaiTamGiac = "Thường";
            }
        }

        // Phương thức hiển thị thông tin
        public void HienThi()
        {
            Console.WriteLine("Cạnh 1: {0}, Cạnh 2: {1}, Cạnh 3: {2}", canh1, canh2, canh3);
            Console.WriteLine("Chu vi: {0}", chuVi);
            Console.WriteLine("Diện tích: {0}", dienTich);
            Console.WriteLine("Loại tam giác: {0}", loaiTamGiac);
            Console.WriteLine("------------------------------");
        }
    }
}
