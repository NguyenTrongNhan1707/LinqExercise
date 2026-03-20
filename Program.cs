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
            Console.WriteLine("Bai15: Loai bo phan tu trung lap");
            List<int> numbers = new List<int>() { 1, 2, 2, 3, 4, 4, 5 };
            Console.WriteLine("Danh sach ban dau: " + string.Join(", ", numbers));
            var distinctNumbers = numbers.Distinct();
            Console.WriteLine("Danh sach sau khi loai bo phan tu trung lap: " + string.Join(", ", distinctNumbers));
        }
        
    }
}