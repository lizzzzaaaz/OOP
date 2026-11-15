using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class StudentTests
    {
        [Theory]
        [InlineData(1)] // допустимая нижняя граница
        [InlineData(6)] // допустимая верхняя граница
        public void Студент_с_допустимым_курсом_создается(int validCourse)
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", validCourse, new[] { 4, 5 }, new AcademicScholarship());

            Assert.Equal(validCourse, student.GetCourse());
        }

        [Theory]
        [InlineData(0)]  // недопустимая нижняя граница
        [InlineData(-1)]
        [InlineData(7)]  // недопустимая верхняя граница
        public void Студент_с_курсом_вне_диапазона_отклоняется(int invalidCourse)
        {
            Assert.Throws<ArgumentException>(() =>
                new BudgetStudent("0193479", "Иванов Иван", invalidCourse, new[] { 4, 5 }, new AcademicScholarship()));
        }

        [Fact]
        public void Перевод_на_следующий_курс_работает_до_шестого()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 5, new[] { 5 }, new AcademicScholarship());

            student.Promote();

            Assert.Equal(6, student.GetCourse());
        }

        [Fact]
        public void Перевод_выше_шестого_курса_запрещен()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 6, new[] { 5 }, new AcademicScholarship());

            Assert.Throws<InvalidOperationException>(() => student.Promote());
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Пустой_номер_зачетки_отклоняется(string invalidId)
        {
            Assert.Throws<ArgumentException>(() =>
                new BudgetStudent(invalidId, "Иванов Иван", 2, new[] { 4 }, new AcademicScholarship()));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Пустое_ФИО_студента_отклоняется(string invalidName)
        {
            Assert.Throws<ArgumentException>(() =>
                new BudgetStudent("0193479", invalidName, 2, new[] { 4 }, new AcademicScholarship()));
        }

        [Fact]
        public void Бюджетник_допускается_при_балле_от_3_и_выше()
        {
            var good = new BudgetStudent("1", "Иванов", 2, new[] { 3, 3 }, new AcademicScholarship());
            var bad = new BudgetStudent("2", "Петров", 2, new[] { 2, 3 }, new AcademicScholarship()); // 2.5

            Assert.True(good.CanBeAdmitted());
            Assert.False(bad.CanBeAdmitted());
        }

        [Fact]
        public void Контрактник_допускается_при_балле_от_2_5_и_выше()
        {
            var good = new ContractStudent("1", "Иванов", 2, new[] { 2, 3 }, new NoScholarship()); // 2.5
            var bad = new ContractStudent("2", "Петров", 2, new[] { 2, 2 }, new NoScholarship());  // 2.0

            Assert.True(good.CanBeAdmitted());
            Assert.False(bad.CanBeAdmitted());
        }

        [Fact]
        public void Обменник_допускается_при_балле_от_3_5_и_выше()
        {
            var good = new ExchangeStudent("1", "Иванов", 2, new[] { 3, 4 }, new AcademicScholarship()); // 3.5
            var bad = new ExchangeStudent("2", "Петров", 2, new[] { 3, 3 }, new AcademicScholarship());  // 3.0

            Assert.True(good.CanBeAdmitted());
            Assert.False(bad.CanBeAdmitted());
        }

        [Fact]
        public void Целевик_допускается_при_балле_от_3_и_отчисляется_ниже_2_8()
        {
            var admitted = new TargetStudent("1", "Смирнов", 2, new[] { 3, 3 }, new AcademicScholarship(), "ООО «ПромГазСервис»", 3);
            var expelled = new TargetStudent("2", "Козлов", 2, new[] { 2, 3 }, new NoScholarship(), "ООО «ПромГазСервис»", 3); // 2.5

            Assert.True(admitted.CanBeAdmitted());
            Assert.True(expelled.ShouldBeExpelled());
        }

        [Fact]
        public void Академическая_стипендия_назначается_при_балле_от_4()
        {
            var stWithScholarship = new BudgetStudent("1", "Иванов", 2, new[] { 4, 4 }, new AcademicScholarship());
            var stWithoutScholarship = new BudgetStudent("2", "Петров", 2, new[] { 3, 4 }, new AcademicScholarship());

            Assert.Equal(2500.0, stWithScholarship.GetScholarship());
            Assert.Equal(0.0, stWithoutScholarship.GetScholarship());
        }
    }
}