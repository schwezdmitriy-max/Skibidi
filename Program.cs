using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ДЗ_студенты_опять
{
    public class Student
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public double AverageGrade { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            List<Student> students = new List<Student>
            {
                new Student { FullName = "Телефон Саша", Age = 20, AverageGrade = 88.5 },
                new Student { FullName = "Крутов Амир", Age = 22, AverageGrade = 94.0 },
                new Student { FullName = "ТожеКрутов Дима", Age = 26, AverageGrade = 82.0 },
                new Student { FullName = "Нетелефонов Платон", Age = 19, AverageGrade = 76.5 },
                new Student { FullName = "Опоздунов Кирилл", Age = 24, AverageGrade = 68.0 },
                new Student { FullName = "Крутой Демьян", Age = 21, AverageGrade = 91.2 }
            };

            Console.WriteLine("  Хорошисты (балл от 75 до 90) ");
            var goodStudents = students
                .Where(s => s.AverageGrade >= 75 && s.AverageGrade <= 90);
            foreach (var s in goodStudents)
            {
                Console.WriteLine($"{s.FullName}: {s.AverageGrade}");
            }
            Console.WriteLine(" Список всех имен ");
            List<string> names = students
                .Select(s => s.FullName)
                .ToList();

            Console.WriteLine(string.Join(", ", names));
            Console.WriteLine(" Сортировка по возрасту ");
            var sortedByAge = students
                .OrderBy(s => s.Age);

            foreach (var s in sortedByAge)
            {
                Console.WriteLine($"{s.FullName} — {s.Age} лет (балл: {s.AverageGrade})");
            }
            Console.WriteLine(" Рейтинг студентов младше 25 лет ");
            var rating = students
                .Where(s => s.Age < 25)
                .OrderByDescending(s => s.AverageGrade)
                .Select(s => $"{s.FullName} - {s.AverageGrade}");

            foreach (var item in rating)
            {
                Console.WriteLine(item);
            }
        }
    }
}
