using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            ScholarshipRule noMoney = new NoScholarship();
            ScholarshipRule baseScholarship = new AcademicScholarship();
            ScholarshipRule topScholarship = new EnhancedScholarship();

            List<Achievement> achievements1 = new List<Achievement>();
            achievements1.Add(new Achievement("Победитель олимпиады по программированию"));

            List<Achievement> achievements2 = new List<Achievement>();
            achievements2.Add(new Achievement("Активное участие в студенческом совете"));
            achievements2.Add(new Achievement("Спортивные достижения"));

            IStudentFactory studentFactory = new StudentFactory(noMoney, baseScholarship, topScholarship);

            Student st1 = studentFactory.CreateBudgetStudent(
                "0193479",
                "Иванов Иван Иванович",
                2,
                new int[] { 5, 5, 5, 4 },
                achievements1);

            Student st2 = studentFactory.CreateContractStudent(
                "0193480",
                "Петрова Анна Сергеевна",
                1,
                new int[] { 3, 4, 4 });

            Student st3 = studentFactory.CreateExchangeStudent(
                "0193481",
                "Сидоров Алексей Владимирович",
                3,
                new int[] { 5, 5, 5, 5 });

            TargetStudent st4 = studentFactory.CreateTargetStudent(
                "0193482",
                "Смирнов Дмитрий Павлович",
                2,
                new int[] { 4, 4, 5, 4 },
                "ООО «ПромГазСервис»",
                3,
                achievements2);

            TargetStudent st5 = new StudentBuilder()
                .WithAchievement("Патент на разработку")
                .WithCourse(4)
                .WithId("0193483")
                .WithFullName("Кузнецова Мария Андреевна")
                .WithGrades(5, 5, 4, 5)
                .WithTarget("ООО «ПромГазСервис»", 2)
                .WithScholarshipRule(topScholarship)
                .BuildTargetStudent();

            Group group = new Group("ИС-21", 6);
            group.AddStudent(st1);
            group.AddStudent(st2);
            group.AddStudent(st3);
            group.AddStudent(st4);
            group.AddStudent(st5);

            Console.WriteLine(group);
            foreach (var st in group.GetStudentsSafe())
            {
                Console.WriteLine($"   - {st}");
            }

            st2.SetScholarshipRule(baseScholarship);
            st2.AddMark(5);
            st1.Promote();

            st4.AddAchievement(new Achievement("Патент на разработку"));

            group.RemoveStudent("0193480");

            Console.WriteLine("\nПосле изменений:");
            Console.WriteLine(group);
            foreach (var st in group.GetStudentsSafe())
            {
                Console.WriteLine($"   - {st}");
            }

            IScholarshipThresholds thresholds = new ScholarshipThresholds(4.0, 5.0);
            ScholarshipEvaluator evaluator = new ScholarshipEvaluator(thresholds);
            Console.WriteLine($"\nУровень стипендии при ср.балле 4.5: {evaluator.EvaluateLevel(4.5)}");

            var benchmark = GradeSheetPoolBenchmark.Run1000SheetsBenchmark();
            Console.WriteLine($"\nБез пула (1000 ведомостей): {benchmark.WithoutPoolElapsed}");
            Console.WriteLine($"С пулом (1000 ведомостей):   {benchmark.WithPoolElapsed}");

            Console.ReadKey();
        }
    }
}