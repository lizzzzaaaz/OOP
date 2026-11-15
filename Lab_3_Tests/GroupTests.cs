using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class GroupTests
    {
        [Fact]
        public void Зачисление_нового_студента_в_группу_успешно()
        {
            var group = new Group("ИС-21", 5);
            var student = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5, 4 }, new AcademicScholarship());

            bool added = group.AddStudent(student);

            Assert.True(added);
            Assert.Single(group.GetStudentsSafe());
        }

        [Fact]
        public void Повторное_зачисление_с_той_же_зачеткой_запрещено()
        {
            var group = new Group("ИС-21", 5);
            var st1 = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5 }, new AcademicScholarship());
            var st2 = new ContractStudent("0193479", "Петров Петр", 2, new[] { 4 }, new NoScholarship());

            group.AddStudent(st1);

            Assert.Throws<InvalidOperationException>(() => group.AddStudent(st2));
        }

        [Fact]
        public void Удаление_существующего_студента_уменьшает_состав_группы()
        {
            var group = new Group("ИС-21", 5);
            group.AddStudent(new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5 }, new AcademicScholarship()));

            bool removed = group.RemoveStudent("0193479");

            Assert.True(removed);
            Assert.Empty(group.GetStudentsSafe());
        }

        [Fact]
        public void Средний_балл_группы_считается_корректно()
        {
            var group = new Group("ИС-21", 5);
            group.AddStudent(new BudgetStudent("1", "Иванов", 2, new[] { 5, 5 }, new AcademicScholarship())); // ср. 5.0
            group.AddStudent(new ContractStudent("2", "Петров", 2, new[] { 3, 3 }, new NoScholarship()));     // ср. 3.0

            Assert.Equal(4.0, group.GetGroupAverage());
        }

        [Fact]
        public void Средний_балл_пустой_группы_равен_нулю()
        {
            var group = new Group("ИС-21", 5);

            Assert.Equal(0.0, group.GetGroupAverage());
        }
    }
}