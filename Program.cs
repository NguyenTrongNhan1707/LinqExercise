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
            Console.WriteLine("Bai19: Cho danh sach so nguyen, tim gia tri xuat hien nhieu nhat");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 2, 3, 4, 2 };
            Console.WriteLine("Danh sach so nguyen: " + string.Join(", ", numbers));
            var CountNumbers = numbers.GroupBy(n => n)
                                  .OrderByDescending(g => g.Count())
                                  .First();
            Console.WriteLine("Gia tri xuat hien nhieu nhat: " + CountNumbers.Key +
                "\nSo lan xuat hien: " + CountNumbers.Count());

        }
        
    }
}