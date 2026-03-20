using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqExercise
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hoten: Nguyen Trong Nhan - MSV: 23115053122125 - LHP: 225LTC#02");
            Console.WriteLine("Bai10: Sap xep sinh vien theo diem giam dan");
            List<Student> students = new List<Student>
            {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6 },
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            var sortedStudents = students.OrderByDescending(s => s.Score);
            Console.WriteLine("Danh sach sinh vien sau khi sap xep:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Score: {student.Score}");
            }
        }
        
    }
}