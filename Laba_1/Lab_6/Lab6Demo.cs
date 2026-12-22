namespace Lab2_OOP
{
    public static class Lab6Demo
    {
        public static void Run()
        {
            Console.WriteLine("\nЛР 6. Приказы и стипендии");
            Student student = BudgetStudent.CreateApplicant("601", "Анна Орлова", new AcademicScholarship());
            Group first = new Group("ИС-1");
            Group second = new Group("ИС-2");
            OrderHistory history = new OrderHistory();
            history.Execute(new EnrollOrder(student, first));
            student.AddMark(5);
            student.AddAchievement(new Achievement("Олимпиада"));

            StudentStream stream = new StudentStream(new AcademicPayment());
            Console.WriteLine($"Академическая: {stream.GetTotal(first.GetStudentsSafe())}");
            stream.SetRule(new AchievementPayment());
            Console.WriteLine($"За достижения: {stream.GetScholarship(student)}");
            stream.SetRule(new SocialPayment());
            Console.WriteLine($"Социальная: {stream.GetScholarship(student)}");

            history.Execute(new CompositeOrder(new TransferOrder(student, first, second),
                new LeaveOrder(student), new ExpelOrder(student, second)));
            Console.WriteLine($"После отчисления: {stream.GetScholarship(student)}");
            history.Undo();
            Console.WriteLine($"После отмены приказов: {first}");

            var grades = new Dictionary<Student, int> { [student] = 5 };
            Console.WriteLine(new ExamSheet().Build("ООП", grades));
            SheetPrinter printer = new SheetPrinter(new CreditFormat());
            Console.WriteLine(printer.Build("ООП", grades));
            printer.SetFormat(new RetakeFormat());
            Console.WriteLine(printer.Build("ООП", grades));
        }
    }
}
