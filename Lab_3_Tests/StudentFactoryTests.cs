using Lab2_OOP;
using NSubstitute;
using Xunit;

namespace Lab_3_Tests
{
    public class StudentFactoryTests
    {
        [Fact]
        public void CreateBudgetStudent_ReturnsBudgetStudentWithAcademicScholarship()
        {
            var factory = new StudentFactory();

            var student = factory.CreateBudgetStudent("1001", "Иванов Иван", 2, new[] { 4, 5, 4 });

            Assert.IsType<BudgetStudent>(student);
            Assert.Equal("Бюджет", student.GetEducationForm().GetName());
            Assert.Equal(2500.0, student.GetScholarship());
        }

        [Fact]
        public void CreateContractStudent_ReturnsContractStudentWithNoScholarship()
        {
            var factory = new StudentFactory();

            var student = factory.CreateContractStudent("1002", "Петрова Анна", 1, new[] { 5, 5, 5 });

            Assert.IsType<ContractStudent>(student);
            Assert.Equal("Контракт", student.GetEducationForm().GetName());
            Assert.Equal(0.0, student.GetScholarship());
        }

        [Fact]
        public void CreateExchangeStudent_ReturnsExchangeStudentWithEnhancedScholarship()
        {
            var factory = new StudentFactory();

            var student = factory.CreateExchangeStudent("1003", "Сидоров Алексей", 3, new[] { 5, 5, 5 });

            Assert.IsType<ExchangeStudent>(student);
            Assert.Equal("Обмен", student.GetEducationForm().GetName());
            Assert.Equal(6000.0, student.GetScholarship());
        }

        [Fact]
        public void CreateTargetStudent_UsesInjectedScholarshipRule()
        {
            var mockRule = Substitute.For<ScholarshipRule>();
            mockRule.CalculateScholarship(Arg.Any<double>()).Returns(9999.0);
            var factory = new StudentFactory(academicScholarshipRule: mockRule);

            var student = factory.CreateTargetStudent("1004", "Смирнов Дмитрий", 2, new[] { 4, 4 }, "ООО «ПромГазСервис»", 3);

            Assert.IsType<TargetStudent>(student);
            Assert.Equal("Целевое", student.GetEducationForm().GetName());
            Assert.Equal("ООО «ПромГазСервис»", student.GetEnterpriseName());
            Assert.Equal(3, student.GetWorkingYearsRequired());
            Assert.Equal(9999.0, student.GetScholarship());
        }
    }
}