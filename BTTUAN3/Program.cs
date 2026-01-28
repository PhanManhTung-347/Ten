using System;
namespace test1
{
    class Program
    {
        public static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine($"Nhap a:");
            int.TryParse(Console.ReadLine(), out a);
            Console.WriteLine($"Nhap b:");
            int.TryParse(Console.ReadLine(), out b);
            Console.WriteLine($"Tong 2 so {a} va {b} la " + (a + b));
        }
    }
}
