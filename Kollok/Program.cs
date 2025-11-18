using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SchoolApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Student studA = new Student();
            Student studB = new Student();
            Student studBagaev = new Student("Багаев Аслан", 4, 4);
            Student studAbaev = new Student("Абаев Георгий", 7, 3.4);
            Student studAtaev = new Student("Атаев Сослан", 5, 3);

            School school = new School("ФизМат");
            school.Add(studB);
            school.Add(studBagaev);
            school.Add(studAbaev);
            school.Add(studA);
            school.Add(studAtaev);

            Console.WriteLine("Исходный список:\n");
            Console.WriteLine(school);

            school.Sort(); // сортировка по алфавиту
            Console.WriteLine("Сортировка по алфавиту:\n");
            Console.WriteLine(school);

            school.Sort(x => x >= 1); // сортировка по классам
            Console.WriteLine("Сортировка по классам:\n");
            Console.WriteLine(school);
        }
    }
}

