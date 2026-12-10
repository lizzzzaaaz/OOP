using Lab2_OOP;
using Xunit;

namespace Lab_3_Tests
{
    public class StudentBuilderTests
    {
        [Fact]
        public void BuildBudgetStudent_OutOfOrderCallsAndDefaultScholarship_BuildsExpectedStudent()
        {
            var student = new StudentBuilder()
                .WithAchievement("Победитель олимпиады")
                .WithGrades(5, 4, 5)
                .WithCourse(2)
                .WithFullName("Иванов Иван")
                .WithId("2001")
                .BuildBudgetStudent();

            Assert.IsType<BudgetStudent>(student);
            Assert.Equal("2001", student.GetId());
            Assert.Equal("Иванов Иван", student.GetFullName());
            Assert.Equal(2, student.GetCourse());
            Assert.Single(student.GetAchievements());
            Assert.Equal(2500.0, student.GetScholarship());
        }


        [Fact]
        public void BuildTargetStudent_WithTargetDataAndCustomRule_BuildsTargetStudent()
        {
            var customRule = new EnhancedScholarship();

            var student = new StudentBuilder()
                .WithId("2002")
                .WithFullName("Смирнов Дмитрий")
                .WithCourse(3)
                .WithGrades(5, 5, 5)
                .WithTarget("ООО «ПромГазСервис»", 4)
                .WithScholarshipRule(customRule)
                .WithAchievement("Патент")
                .BuildTargetStudent();

            Assert.IsType<TargetStudent>(student);
            Assert.Equal("ООО «ПромГазСервис»", student.GetEnterpriseName());
            Assert.Equal(4, student.GetWorkingYearsRequired());
            Assert.Equal(6000.0, student.GetScholarship());
        }
        [Fact]
        public void BuildBudgetStudent_WithoutId_ThrowsException()
        {
            var builder = new StudentBuilder()
                .WithFullName("Иванов Иван");

            Assert.ThrowsAny<Exception>(() => builder.BuildBudgetStudent());
        }
    }
}