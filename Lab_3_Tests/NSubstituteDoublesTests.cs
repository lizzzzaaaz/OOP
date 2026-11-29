using System;
using NSubstitute;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class NSubstituteDoublesTests
    {
        [Fact]
        public void clock_mock_returns_configured_date_and_is_called_once()
        {
            var clock = Substitute.For<IClock>();
            clock.UtcNow.Returns(new DateTime(2026, 4, 10));

            string semester = SemesterResolver.GetCurrentSemester(clock);

            Assert.Equal("spring_summer", semester);
            var _ = clock.Received(1).UtcNow;
        }

        [Fact]
        public void random_picker_mock_selects_expected_ticket()
        {
            var picker = Substitute.For<IRandomPicker>();
            picker.NextInt(1, 21).Returns(7);

            int ticket = ExamTicketSelector.PickTicket(picker, 20);

            Assert.Equal(7, ticket);
            picker.Received(1).NextInt(1, 21);
        }

        [Fact]
        public void group_storage_mock_receives_student_when_added()
        {
            var storage = Substitute.For<IGroupStorage>();
            var student = new ContractStudent("0193480", "Petrov Petr", 2, new[] { 3, 4 }, new NoScholarship());

            storage.Add(student);

            storage.Received(1).Add(student);
        }
    }
}