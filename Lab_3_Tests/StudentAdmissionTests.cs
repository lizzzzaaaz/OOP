using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class StudentAdmissionTests
    {
        [Fact]
        public void budget_student_is_admitted_with_average_at_least_3()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 3, 3 }, new NoScholarship());

            Assert.True(student.CanBeAdmitted());
        }

        [Fact]
        public void budget_student_is_not_admitted_with_average_below_3()
        {
            var student = new BudgetStudent("0193479", "Иванов Иван", 2, new[] { 2, 3, 3 }, new NoScholarship());

            Assert.False(student.CanBeAdmitted());
        }

        [Fact]
        public void contract_student_is_admitted_with_average_at_least_2_5()
        {
            var student = new ContractStudent("0193480", "Петров Петр", 2, new[] { 2, 3 }, new NoScholarship());

            Assert.True(student.CanBeAdmitted());
        }

        [Fact]
        public void contract_student_is_not_admitted_with_average_below_2_5()
        {
            var student = new ContractStudent("0193480", "Петров Петр", 2, new[] { 2, 2 }, new NoScholarship());

            Assert.False(student.CanBeAdmitted());
        }

        [Fact]
        public void exchange_student_is_admitted_with_average_at_least_3_5()
        {
            var student = new ExchangeStudent("0193481", "Сидоров Алексей", 3, new[] { 3, 4 }, new NoScholarship());

            Assert.True(student.CanBeAdmitted());
        }

        [Fact]
        public void exchange_student_is_not_admitted_with_average_below_3_5()
        {
            var student = new ExchangeStudent("0193481", "Сидоров Алексей", 3, new[] { 3, 3 }, new NoScholarship());

            Assert.False(student.CanBeAdmitted());
        }

        [Fact]
        public void academic_scholarship_is_paid_only_for_average_at_least_4()
        {
            var eligible = new BudgetStudent("1", "Иванов", 2, new[] { 4, 4 }, new AcademicScholarship());
            var ineligible = new BudgetStudent("2", "Петров", 2, new[] { 3, 4 }, new AcademicScholarship());

            Assert.Equal(2500.0, eligible.GetScholarship());
            Assert.Equal(0.0, ineligible.GetScholarship());
        }
    }
}