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
            Console.WriteLine("Bai1: Loc so chan");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var evenNumbers = numbers.Where(n => n % 2 == 0);

            Console.WriteLine("Cac so chan la: " + string.Join(", ", evenNumbers));
            Console.ReadLine();
        }
    }
}