using System;

namespace GiaiPTBac2_OOP
{
    // ===============================
    // LỚP GIẢI PHƯƠNG TRÌNH BẬC 1
    // ax + b = 0
    // ===============================
    class PTBac1
    {
        protected double a, b;

        // Constructor
        public PTBac1(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        // Hàm giải
        public virtual void GiaiPT()
        {
            Console.WriteLine("\n--- GIAI PHUONG TRINH BAC 1 ---");

            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("PT vo so nghiem");
                else
                    Console.WriteLine("PT vo nghiem");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"PT co nghiem: x = {x}");
            }
        }
    }

    // ==================================
    // LỚP GIẢI PHƯƠNG TRÌNH BẬC 2 (KẾ THỪA)
    // ax^2 + bx + c = 0
    // ==================================
    class PTBac2 : PTBac1
    {
        private double c;

        // Constructor
        public PTBac2(double a, double b, double c)
            : base(a, b)
        {
            this.c = c;
        }

        // Ghi đè hàm giải PT
        public override void GiaiPT()
        {
            Console.WriteLine("\n--- GIAI PHUONG TRINH BAC 2 ---");

            // Nếu a = 0 => trở thành PT bậc 1
            if (a == 0)
            {
                Console.WriteLine("Chuyen ve PT bac 1:");
                base.GiaiPT();
                return;
            }

            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                Console.WriteLine("PT vo nghiem");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"PT co nghiem kep: x = {x}");
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("PT co 2 nghiem phan biet:");
                Console.WriteLine($"x1 = {x1}");
                Console.WriteLine($"x2 = {x2}");
            }
        }
    }

    // ==========================
    // CHƯƠNG TRÌNH CHÍNH
    // ==========================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("NHAP HE SO PHUONG TRINH BAC 2");

            Console.Write("Nhap a = ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Nhap b = ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Nhap c = ");
            double c = double.Parse(Console.ReadLine());

            // Tạo đối tượng PT bậc 2
            PTBac2 pt = new PTBac2(a, b, c);

            // Gọi hàm giải
            pt.GiaiPT();

            Console.ReadKey();
        }
    }
}

