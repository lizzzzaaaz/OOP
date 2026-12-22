using Lab2_OOP;

namespace Lab_3_Tests
{
    public class Lab6Tests
    {
        private readonly Student _student = BudgetStudent.CreateApplicant("123", "Иван", new AcademicScholarship());
        private readonly Group _first = new Group("А");
        private readonly Group _second = new Group("Б");

        [Fact]
        public void ChangeScholarshipForSameStream()
        {
            _student.AddMark(4);
            var stream = new StudentStream(new AcademicPayment());
            Assert.Equal(0, stream.GetScholarship(_student));
            _student.Enroll();
            Assert.Equal(2500, stream.GetScholarship(_student));
            stream.SetRule(new AchievementPayment());
            Assert.Equal(0, stream.GetScholarship(_student));
            _student.AddAchievement(new Achievement("Олимпиада"));
            Assert.Equal(6000, stream.GetScholarship(_student));
            stream.SetRule(new SocialPayment());
            Assert.Equal(3000, stream.GetScholarship(_student));
            _student.TakeLeave();
            Assert.Equal(0, stream.GetScholarship(_student));
            Assert.Equal(0, _student.GetScholarship());
            _student.Resume();
            Assert.Equal(2500, _student.GetScholarship());
            _student.Graduate();
            Assert.Equal(0, stream.GetScholarship(_student));
        }

        [Fact]
        public void AllTransitions()
        {
            Check(new Applicant(), typeof(Studying), null, null, null, null, null);
            Check(new Studying(), null, typeof(AcademicLeave), null, typeof(Expelled), typeof(GraduateState), typeof(Studying));
            Check(new AcademicLeave(), null, null, typeof(Studying), typeof(Expelled), null, null);
            Check(new Expelled(), null, null, null, null, null, null);
            Check(new GraduateState(), null, null, null, null, null, null);
        }

        private void Check(StudentState state, params Type?[] expected)
        {
            Func<StudentState>[] actions = { state.Enroll, state.TakeLeave, state.Resume,
                state.Expel, state.Graduate, state.Transfer };

            for (int i = 0; i < actions.Length; i++)
            {
                if (expected[i] == null)
                    Assert.Throws<InvalidOperationException>(() => { actions[i](); });
                else
                    Assert.Equal(expected[i], actions[i]().GetType());
            }
        }

        [Fact]
        public void UndoFourOrders()
        {
            var history = new OrderHistory();
            _student.AddMark(5);
            var before = (_student.GetId(), _student.GetFullName(), _student.GetCourse(),
                _student.GetAverageGrade(), _student.State.GetType(), _student.GetScholarship());

            history.Execute(new EnrollOrder(_student, _first));
            history.Execute(new TransferOrder(_student, _first, _second));
            history.Execute(new LeaveOrder(_student));
            history.Execute(new ExpelOrder(_student, _second));
            Assert.IsType<Expelled>(_student.State);
            Assert.Empty(_second.GetStudentsSafe());
            history.Undo();
            Assert.IsType<AcademicLeave>(_student.State);
            Assert.Same(_student, Assert.Single(_second.GetStudentsSafe()));
            history.Undo();
            Assert.IsType<Studying>(_student.State);
            history.Undo();
            Assert.Same(_student, Assert.Single(_first.GetStudentsSafe()));
            history.Undo();
            Assert.Empty(_first.GetStudentsSafe());
            Assert.Empty(_second.GetStudentsSafe());
            Assert.Equal(before, (_student.GetId(), _student.GetFullName(), _student.GetCourse(),
                _student.GetAverageGrade(), _student.State.GetType(), _student.GetScholarship()));
            Assert.Throws<InvalidOperationException>(() => history.Undo());
        }

        [Fact]
        public void CompositeRestoresGroupOrder()
        {
            new EnrollOrder(_student, _first).Execute();
            _first.AddStudent(new BudgetStudent("456", "Олег", 1, new[] { 4 }, new NoScholarship()));
            var before = _first.GetStudentsSafe();
            var orders = new CompositeOrder(new TransferOrder(_student, _first, _second),
                new LeaveOrder(_student), new ExpelOrder(_student, _second));
            orders.Execute();
            Assert.IsType<Expelled>(_student.State);
            orders.Undo();
            Assert.IsType<Studying>(_student.State);
            Assert.Equal(before, _first.GetStudentsSafe());
            Assert.Empty(_second.GetStudentsSafe());
        }

        [Fact]
        public void FailedCompositeRollsBack()
        {
            var orders = new CompositeOrder(new EnrollOrder(_student, _first),
                new LeaveOrder(_student), new LeaveOrder(_student));
            Assert.Throws<InvalidOperationException>(() => orders.Execute());
            Assert.IsType<Applicant>(_student.State);
            Assert.Empty(_first.GetStudentsSafe());
        }

        [Fact]
        public void SheetsHaveSameStepOrder()
        {
            var grades = new Dictionary<Student, int> { [_student] = 2 };
            string exam = new ExamSheet().Build("ООП", grades);
            string credit = new CreditSheet().Build("ООП", grades);
            Assert.Equal(new[] { "Экзамен: ООП", "Иван — 2", "Всего студентов: 1" }, exam.Split(Environment.NewLine));
            Assert.Equal(new[] { "Зачёт: ООП", "Иван — не зачтено", "Сдали: 0 из 1" }, credit.Split(Environment.NewLine));

            var printer = new SheetPrinter(new ExamFormat());
            Assert.Equal(exam, printer.Build("ООП", grades));
            printer.SetFormat(new CreditFormat());
            Assert.Equal(credit, printer.Build("ООП", grades));
            printer.SetFormat(new RetakeFormat());
            Assert.StartsWith("Пересдача: ООП", printer.Build("ООП", grades));
        }
    }
}
