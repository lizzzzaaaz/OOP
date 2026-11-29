using System;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class StudentTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(6)]
        public void course_in_valid_range_on_creation_is_allowed(int validCourse)
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", validCourse, new[] { 4 }, new NoScholarship());

            Assert.Equal(validCourse, student.GetCourse());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(7)]
        public void course_out_of_range_on_creation_is_rejected(int invalidCourse)
        {
            Assert.Throws<ArgumentException>(() =>
                new BudgetStudent("0193479", "Иванов Иван", invalidCourse, new[] { 4 }, new NoScholarship()));
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(5, 6)]
        public void promote_up_to_max_course_is_allowed(int startCourse, int expectedCourse)
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", startCourse, new[] { 4 }, new NoScholarship());

            student.Promote();

            Assert.Equal(expectedCourse, student.GetCourse());
        }

        [Fact]
        public void promote_from_sixth_course_is_forbidden()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 6, new[] { 4 }, new NoScholarship());

            Assert.Throws<InvalidOperationException>(() => student.Promote());
        }

        [Fact]
        public void student_id_does_not_change_after_mutations()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 4, 5 }, new AcademicScholarship());

            student.Promote();
            student.AddMark(5);

            Assert.Equal("0193479", student.GetId());
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void empty_student_id_is_rejected(string? invalidId)
        {
            Assert.Throws<ArgumentException>(() =>
                new BudgetStudent(invalidId!, "Иванов Иван", 2, new[] { 4 }, new NoScholarship()));
        }
    }
}