using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp
{
    public class Student
    {
        private static int counter = 0;

        public string FIO { get; set; }
        public int Grade { get; set; }
        public double Performance { get; set; }
        public Stage Stage { get; set; }

        public Student()
        {
            FIO = ((char)('A' + counter)).ToString();
            counter++;

            Random rnd = new Random(Guid.NewGuid().GetHashCode());
            Grade = rnd.Next(1, 12);
            Performance = Math.Round(rnd.NextDouble() * 5, 1);

            UpdateStage();
        }

        public Student(string fio, int grade, double perf)
        {
            FIO = fio;
            Grade = grade;
            Performance = perf;

            UpdateStage();
        }

        private void UpdateStage()
        {
            if (Grade <= 4)
                Stage = Stage.elementary;
            else if (Grade <= 8)
                Stage = Stage.secondary;
            else
                Stage = Stage.higher;
        }

        public void Pass()
        {
            if (Grade < 11)
                Grade++;
            UpdateStage();
        }

        public override string ToString()
        {
            string stageRu =
                Stage == Stage.elementary ? "младшая школа" :
                Stage == Stage.secondary ? "средняя школа" :
                "старшая школа";

            return $"{FIO}, {stageRu}, {Grade} класс, {Performance} балла";
        }
    }
}
