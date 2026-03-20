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
            Console.WriteLine("Bai7:Kiem tra so co lon hon 10 khong");
            List<int> numbers = new List<int>() { 1, 20, 9, 11, 8, 2, 3, 44, 21, 10 };
            Console.WriteLine("Danh sach so: " + string.Join(", ", numbers));
            bool result = numbers.Any(n => n > 10);
            Console.WriteLine("Co so nao lon hon 10 khong? \n" + (result ? "Co" : "Khong") );
        }
    }
}