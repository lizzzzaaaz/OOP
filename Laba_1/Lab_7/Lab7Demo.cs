namespace Lab2_OOP
{
    public class ProgressScreen
    {
        public void Show(GradeAdded message)
        {
            Console.WriteLine($"Успеваемость. {message.Student.GetFullName()} — {message.Grade}");
        }
    }

    public static class Lab7Demo
    {
        public static void Run()
        {
            Console.WriteLine("\nЛР 7. Студенты и группа");
            Student student = BudgetStudent.CreateApplicant("701", "Анна Орлова", new AcademicScholarship());
            Group group = new Group("ИС-1");
            EnrollmentForm form = new EnrollmentForm(student, 1);
            form.SelectedGroup.SetValue(group);
            form.Education.SetValue("Бюджет");
            form.Documents.SetValue(true);
            form.Button.Click();
            Console.WriteLine("Зачисление выполнено. " + group);

            GradeBook book = new GradeBook();
            RatingObserver rating = new RatingObserver();
            AdmissionObserver admission = new AdmissionObserver();
            Curator curator = new Curator();
            ProgressScreen screen = new ProgressScreen();
            EventBus bus = new EventBus();

            book.Subscribe(rating.Update);
            book.Subscribe(admission.Update);
            book.Subscribe(bus.Publish<GradeAdded>);
            bus.Subscribe<GradeAdded>(curator.Notify);
            bus.Subscribe<GradeAdded>(screen.Show);

            book.AddGrade(student, 4);
            Console.WriteLine("Рейтинг: " + rating.GetRating(student.GetId()));
            Console.WriteLine("Допуск по оценкам: " + admission.IsAdmitted(student.GetId()));
            Console.WriteLine("Куратору: " + curator.GetMessages()[0]);

            ExamAdmission checks = new ExamAdmission(new AttendanceCheck(), new WorksCheck(),
                new DebtsCheck(), new TuitionCheck());
            ExamData data = new ExamData();
            data.Attendance = 90;
            data.AllWorksSubmitted = true;
            data.HasDebts = false;
            data.TuitionPaid = true;
            Console.WriteLine(checks.Check(data));

            ExamGradeSheet sheet = new ExamGradeSheet();
            sheet.SubjectName = "ООП";
            sheet.GroupName = "ИС-1";
            sheet.Grades.Add(4);
            sheet.Grades.Add(5);
            try
            {
                sheet.Recalculate(1);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine(error.Message);
            }
            Console.WriteLine("После отката: " + string.Join(", ", sheet.Grades));
        }
    }
}
