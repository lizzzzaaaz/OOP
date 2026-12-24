using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    internal class Program
    {
        private sealed class SampleDeaneryXmlSource : IDeaneryXmlSource
        {
            public string ExportStudentsXml() => """
                <students>
                    <student>
                        <id>0193490</id>
                        <fullName>Морозов Артём Сергеевич</fullName>
                        <courseRoman>II</courseRoman>
                        <educationFormCode>1</educationFormCode>
                        <grades>5, 4, 5, 4</grades>
                    </student>
                    <student>
                        <id>0193491</id>
                        <fullName>Орлова Дарья Михайловна</fullName>
                        <courseRoman>III</courseRoman>
                        <educationFormCode>4</educationFormCode>
                        <grades>5, 5, 4, 5</grades>
                        <enterpriseName>ООО «ПромГазСервис»</enterpriseName>
                        <workingYearsRequired>3</workingYearsRequired>
                    </student>
                </students>
                """;
        }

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

            // =========================================================
            // Структурные паттерны (5 заданий)
            // =========================================================

            // 1. Декоратор (Decorator) — поверх базового расчёта рейтинга навешиваем ретраи, кеш и логирование
            Console.WriteLine("\n--- 1. Декоратор (Decorator) ---");
            var logs = new List<string>();
            IRatingService ratingService = new LoggingRatingServiceDecorator(
                new CachingRatingServiceDecorator(
                    new RetryingRatingServiceDecorator(
                        new BaseRatingService(),
                        maxRetries: 2)),
                logs);

            Console.WriteLine($"Рейтинг st1 (1-й вызов): {ratingService.GetRating(st1):F2}");
            Console.WriteLine($"Рейтинг st1 (2-й вызов, из кеша): {ratingService.GetRating(st1):F2}");
            foreach (var entry in logs)
            {
                Console.WriteLine($"   [Лог]: {entry}");
            }

            // 2. Компоновщик (Composite) — дерево узлов и листьев студентов с подсчётом количества и среднего балла
            Console.WriteLine("\n--- 2. Компоновщик (Composite) ---");
            var facultyRoot = new StudentCompositeNode("Физтех");
            var groupNode1 = new StudentCompositeNode("Группа ИС-21");
            groupNode1.Add(new StudentLeaf(st1));
            groupNode1.Add(new StudentLeaf(st3));

            var groupNode2 = new StudentCompositeNode("Группа целевиков");
            groupNode2.Add(new StudentLeaf(st4));
            groupNode2.Add(new StudentLeaf(st5));

            facultyRoot.Add(groupNode1);
            facultyRoot.Add(groupNode2);

            Console.WriteLine($"Узел '{facultyRoot.Name}': студентов = {facultyRoot.GetStudentCount()}, средний балл = {facultyRoot.GetAverageGrade():F2}");
            Console.WriteLine($"Узел '{groupNode1.Name}': студентов = {groupNode1.GetStudentCount()}, средний балл = {groupNode1.GetAverageGrade():F2}");

            // 3. Адаптер (Adapter) — преобразуем XML-выгрузку деканата в список Student через IStudentSource
            Console.WriteLine("\n--- 3. Адаптер (Adapter) ---");
            IDeaneryXmlSource xmlSource = new SampleDeaneryXmlSource();
            IStudentSource studentSource = new DeaneryXmlStudentAdapter(xmlSource, studentFactory);
            IReadOnlyList<Student> importedStudents = studentSource.GetStudents();
            foreach (var imported in importedStudents)
            {
                Console.WriteLine($"   Импортирован: {imported.GetId()} — {imported.GetFullName()} (курс {imported.GetCourse()}, ср. балл {imported.GetAverageGrade():F2})");
            }

            // 4. Фасад (Facade) — зачисление студента одним методом Enroll
            Console.WriteLine("\n--- 4. Фасад (Facade) ---");
            var enrollmentFacade = new StudentEnrollmentFacade(
                new DocumentVerificationService(),
                new StudentRecordService(studentFactory),
                new GroupAssignmentService(),
                new RecordBookService());

            EnrollmentResult enrolled = enrollmentFacade.Enroll(
                studentId: "0193484",
                fullName: "Волкова Екатерина Сергеевна",
                course: 1,
                isBudget: true,
                grades: new[] { 5, 4, 5, 5 },
                documents: new[] { "Passport", "HighSchoolDiploma" },
                preferredGroup: "ИС-21",
                achievements: achievements1);

            Console.WriteLine($"Зачислен: {enrolled.Student.GetFullName()}, группа: {enrolled.GroupName}, зачётка: {enrolled.RecordBookNumber}");

            // 5. Заместитель (Proxy) — ленивая загрузка оценок и кеш дисциплин семестра
            Console.WriteLine("\n--- 5. Заместитель (Proxy) ---");
            IAcademicDataService realAcademicService = new RealAcademicDataService();
            IAcademicDataService academicProxy = new AcademicDataProxy(realAcademicService);

            Console.WriteLine("Прокси создан — запросы в реальный сервис ещё не уходили.");

            var st1GradesFirst = academicProxy.GetStudentGrades(st1.GetId());
            var st1GradesSecond = academicProxy.GetStudentGrades(st1.GetId());
            Console.WriteLine($"Оценки {st1.GetId()} (повторный вызов): {string.Join(", ", st1GradesSecond)}");

            var sem2First = academicProxy.GetSemesterDisciplines(2);
            var sem2Second = academicProxy.GetSemesterDisciplines(2);
            Console.WriteLine($"Дисциплины 2 семестра (повторный вызов): {string.Join(", ", sem2Second)}");

            Lab6Demo.Run();
            if (!Console.IsInputRedirected)
                Console.ReadKey();

            Lab6Demo.Run();
            Lab7Demo.Run();
        }
    }
}