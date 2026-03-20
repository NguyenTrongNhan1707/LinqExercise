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
            Console.WriteLine("Bai2: Loc cac so lon hon 5");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var result = numbers.Where(n => n > 5);

            Console.WriteLine("Cac so > 5 la: " + string.Join(", ", result));
            Console.ReadLine();
        }
    }
}