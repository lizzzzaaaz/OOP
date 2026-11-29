using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class GroupTests
    {
        [Fact]
        public void adding_student_with_unique_id_is_allowed()
        {
            var group = new Group("ИС-21", 5);
            var student = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5, 4 }, new AcademicScholarship());

            bool added = group.AddStudent(student);

            Assert.True(added);
            Assert.Single(group.GetStudentsSafe());
        }

        [Fact]
        public void adding_student_with_duplicate_id_is_forbidden()
        {
            var group = new Group("ИС-21", 5);
            var first = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5 }, new AcademicScholarship());
            var duplicate = new ContractStudent("0193479", "Петров Петр", 2, new[] { 4 }, new NoScholarship());
            group.AddStudent(first);

            Assert.Throws<InvalidOperationException>(() => group.AddStudent(duplicate));
        }

        [Fact]
        public void removing_existing_student_by_id_frees_slot()
        {
            var group = new Group("ИС-21", 5);
            group.AddStudent(new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 5 }, new AcademicScholarship()));

            bool removed = group.RemoveStudent("0193479");

            Assert.True(removed);
            Assert.Empty(group.GetStudentsSafe());
        }

        [Fact]
        public void group_average_is_calculated_across_all_students()
        {
            var group = new Group("ИС-21", 5);
            group.AddStudent(new BudgetStudent("1", "Иванов", 2, new[] { 5, 5 }, new AcademicScholarship()));
            group.AddStudent(new ContractStudent("2", "Петров", 2, new[] { 3, 3 }, new NoScholarship()));

            Assert.Equal(4.0, group.GetGroupAverage());
        }
    }
}