using System;

namespace CobanCsharp
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Nhap so ");
            int a = Convert.ToInt32(Console.Read());
            int ketqua = Myfunction.Reverse(a);
            Console.WriteLine($"deserve {a} la {ketqua}");
            Console.ReadLine();

          /*  Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Nhap so nguyen 1");
            int a = Convert.ToInt32(Console.Read());
            Console.WriteLine("Nhap so nguyen 2");
            int b = Convert.ToInt32(Console.Read());
            int ketqua = Myfunction.USCLN(a, b);
            Console.WriteLine($"USCLN cua {a} va {b} la {ketqua}");
            Console.ReadLine();*/
        }
    }
}