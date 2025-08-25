using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CobanCsharp
{
    internal class Myfunction
    {
        public static int Reverse(int n)
        {
            int a = 0;
            n = Math.Abs(n);  // tri tuyet doi --> so khong am
            while (n > 0)
            {
                a = a * 10;     // nhan 10 de cong don cac so hang don vi c?a n
                a = a + n % 10;  // lay so hang don vi cua n
                n = n / 10;      // bo so hang don vi cua n
            }
            return a;
        }
        public static int USCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (a != b)
            {
                if (a > b)
                    a = a - b;
                else
                    b = b - a;
            }
            return a;   // return b;
        }
    }
}
