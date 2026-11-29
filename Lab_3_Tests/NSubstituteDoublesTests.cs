using System;
using System.Collections.Generic;
using NSubstitute;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class NSubstituteDoublesTests
    {
        [Fact]
        public void semester_is_determined_using_clock_substitute()
        {
            IClock clock = Substitute.For<IClock>();
            clock.UtcNow.Returns(new DateTime(2026, 4, 10));

            string semester = SemesterResolver.GetCurrentSemester(clock);

            Assert.Equal("spring_summer", semester);
        }

        [Fact]
        public void ticket_is_selected_using_random_picker_substitute()
        {
            IRandomPicker picker = Substitute.For<IRandomPicker>();
            picker.NextInt(1, 26).Returns(12);

            int ticket = ExamTicketSelector.PickTicket(picker, 25);

            Assert.Equal(12, ticket);
            picker.Received(1).NextInt(1, 26);
        }

        [Fact]
        public void group_storage_substitute_receives_added_student()
        {
            IGroupStorage storage = Substitute.For<IGroupStorage>();
            var expectedList = new List<Student>();
            var student = new BudgetStudent("0193479", "Ivanov Ivan", 2, new[] { 4, 5 }, new AcademicScholarship());
            expectedList.Add(student);
            storage.GetAll().Returns(expectedList);

            storage.Add(student);
            IReadOnlyList<Student> students = storage.GetAll();

            storage.Received(1).Add(student);
            Assert.Single(students);
        }
    }
}