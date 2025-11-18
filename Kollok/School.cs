using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SchoolApp
{
    public class School
    {
        public string Name { get; set; }
        private List<Student> listStudents = new List<Student>();

        public School(string name)
        {
            Name = name;
        }

        public void Add(Student s)
        {
            listStudents.Add(s);
        }

        public void Sort()   // сортировка по алфавиту
        {
            listStudents = listStudents
                .OrderBy(s => s.FIO)
                .ToList();
        }

        public void Sort(Func<int, bool> rule) // сортировка по классам
        {
            if (rule(1))
            {
                listStudents = listStudents
                    .OrderBy(s => s.Grade)
                    .ThenBy(s => s.FIO)
                    .ToList();
            }
            else
            {
                Sort();
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < listStudents.Count; i++)
                sb.AppendLine($"{i + 1}. {listStudents[i]}");

            return sb.ToString();
        }
    }
}
