using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hoten: Nguyen Trong Nhan - MSV: 23115053122125 - LHP: 225LTC#02");
            Console.WriteLine("Bai4: Sap xep giam dan");

            List<int> numbers = new List<int> { 1, 2, 5, 6, 9, 10, 4, 19 };
            Console.WriteLine("Cac so ban dau: " + string.Join(", ", numbers));
            var result = numbers.OrderByDescending(n => n);

            Console.WriteLine("Cac so duoc sap xep theo trinh tu giam dan: " + string.Join(", ", result));
            Console.ReadLine();
        }
    }
}
