using Lab2_OOP;

namespace Lab_3_Tests
{
    public class Lab7Tests
    {
        private readonly Student _student = BudgetStudent.CreateApplicant("701", "Анна", new AcademicScholarship());
        private readonly GradeBook _book = new GradeBook();
        private int _calls;

        [Fact]
        public void AllObserversReceiveGrade()
        {
            RatingObserver rating = new RatingObserver();
            AdmissionObserver admission = new AdmissionObserver();
            Curator curator = new Curator();
            _book.Subscribe(rating.Update);
            _book.Subscribe(admission.Update);
            _book.Subscribe(curator.Notify);
            _student.Enroll();
            _book.AddGrade(_student, 5);
            Assert.Equal(_student.GetRating(), rating.GetRating("701"));
            Assert.True(admission.IsAdmitted("701"));
            Assert.Contains("Анна", Assert.Single(curator.GetMessages()));
        }

        private void StopListening(GradeAdded message)
        {
            _calls++;
            _book.Unsubscribe(StopListening);
        }

        private void Fail(GradeAdded message)
        {
            throw new InvalidOperationException("Ошибка подписчика");
        }

        [Fact]
        public void UnsubscribeAndErrorDoNotStopDelivery()
        {
            Curator curator = new Curator();
            _book.Subscribe(StopListening);
            _book.Subscribe(Fail);
            _book.Subscribe(curator.Notify);
            _book.AddGrade(_student, 3);
            _book.AddGrade(_student, 4);
            Assert.Equal(1, _calls);
            Assert.Equal(2, curator.GetMessages().Length);
        }

        [Fact]
        public void BusDeliversOnlyMatchingEvents()
        {
            EventBus bus = new EventBus();
            Curator first = new Curator();
            Curator second = new Curator();
            List<string> other = new List<string>();
            bus.Subscribe<GradeAdded>(first.Notify);
            bus.Subscribe<GradeAdded>(second.Notify);
            bus.Subscribe<string>(other.Add);
            _book.Subscribe(bus.Publish<GradeAdded>);
            _book.AddGrade(_student, 4);
            Assert.Single(first.GetMessages());
            Assert.Single(second.GetMessages());
            Assert.Empty(other);
            bus.Unsubscribe<GradeAdded>(first.Notify);
            _book.AddGrade(_student, 5);
            Assert.Single(first.GetMessages());
            Assert.Equal(2, second.GetMessages().Length);
        }

        [Fact]
        public void FormChecksGroupEducationDocumentsAndPlaces()
        {
            EnrollmentForm form = new EnrollmentForm(_student, 1);
            Group group = new Group("ИС-1");
            form.Documents.SetValue(true);
            form.Education.SetValue("Бюджет");
            Assert.False(form.Button.IsEnabled());
            form.SelectedGroup.SetValue(group);
            Assert.True(form.Button.IsEnabled());
            form.Education.SetValue("Контракт");
            Assert.False(form.Button.IsEnabled());
            form.Education.SetValue("Бюджет");
            form.Documents.SetValue(false);
            Assert.False(form.Button.IsEnabled());
            form.Documents.SetValue(true);
            Assert.True(form.Button.IsEnabled());
            group.AddStudent(new BudgetStudent("702", "Иван", 1, new int[0], new NoScholarship()));
            Assert.Throws<InvalidOperationException>(form.Button.Click);
            Assert.False(form.Button.IsEnabled());
            group.RemoveStudent("702");
            form.Update();
            form.Button.Click();
            Assert.Same(_student, Assert.Single(group.GetStudentsSafe()));
            Assert.False(form.Button.IsEnabled());
        }

        [Theory]
        [InlineData(75, true, false, true, "Допущен к экзамену.")]
        [InlineData(74, false, true, false, "Посещаемость должна быть от 75 до 100 процентов.")]
        [InlineData(80, false, true, false, "Сданы не все работы.")]
        [InlineData(80, true, true, false, "Есть задолженности.")]
        [InlineData(80, true, false, false, "Обучение не оплачено.")]
        public void FirstFailedCheckStopsChain(int attendance, bool works, bool debts, bool paid, string expected)
        {
            ExamAdmission chain = new ExamAdmission(new AttendanceCheck(), new WorksCheck(),
                new DebtsCheck(), new TuitionCheck());
            ExamData data = new ExamData();
            data.Attendance = attendance;
            data.AllWorksSubmitted = works;
            data.HasDebts = debts;
            data.TuitionPaid = paid;
            Assert.Equal(expected, chain.Check(data));
        }

        [Fact]
        public void SnapshotKeepsOriginalData()
        {
            ExamGradeSheet sheet = new ExamGradeSheet();
            sheet.SubjectName = "ООП";
            sheet.GroupName = "ИС-1";
            sheet.Grades.AddRange(new int[] { 3, 4 });
            ExamGradeSheet.ISnapshot saved = sheet.Save();
            sheet.Recalculate(1);
            Assert.Equal(new int[] { 4, 5 }, sheet.Grades);
            sheet.Reset();
            sheet.Restore(saved);
            Assert.Equal("ООП", sheet.SubjectName);
            Assert.Equal("ИС-1", sheet.GroupName);
            Assert.Equal(new int[] { 3, 4 }, sheet.Grades);
        }

        [Fact]
        public void BadGradeRollsBackEarlierChanges()
        {
            ExamGradeSheet sheet = new ExamGradeSheet();
            sheet.Grades.AddRange(new int[] { 3, 5 });
            Assert.Throws<InvalidOperationException>(delegate { sheet.Recalculate(1); });
            Assert.Equal(new int[] { 3, 5 }, sheet.Grades);
        }
    }
}
