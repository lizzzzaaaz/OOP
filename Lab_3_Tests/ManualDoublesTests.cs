using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public interface IClock
    {
        DateTime UtcNow { get; }
    }

    public interface IRandomPicker
    {
        int NextInt(int minInclusive, int maxExclusive);
    }

    public interface IGroupStorage
    {
        void Add(Student student);
        IReadOnlyList<Student> GetAll();
    }

    public sealed class FakeClock : IClock
    {
        public DateTime UtcNow { get; set; }

        public FakeClock(DateTime fixedNow)
        {
            UtcNow = fixedNow;
        }
    }

    public sealed class FakeRandomPicker : IRandomPicker
    {
        private readonly int _fixedValue;

        public FakeRandomPicker(int fixedValue)
        {
            _fixedValue = fixedValue;
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            return _fixedValue;
        }
    }

    public sealed class FakeGroupStorage : IGroupStorage
    {
        private readonly List<Student> _students;

        public FakeGroupStorage()
        {
            _students = new List<Student>();
        }

        public void Add(Student student)
        {
            _students.Add(student);
        }

        public IReadOnlyList<Student> GetAll()
        {
            return _students.ToList();
        }
    }

    public static class SemesterResolver
    {
        public static string GetCurrentSemester(IClock clock)
        {
            int month = clock.UtcNow.Month;

            if (month >= 9 || month == 1)
            {
                return "autumn_winter";
            }

            return "spring_summer";
        }
    }

    public static class ExamTicketSelector
    {
        public static int PickTicket(IRandomPicker picker, int totalTickets)
        {
            if (totalTickets <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalTickets));
            }

            return picker.NextInt(1, totalTickets + 1);
        }
    }

    public class ManualDoublesTests
    {
        [Fact]
        public void current_semester_is_determined_from_fake_clock()
        {
            var clock = new FakeClock(new DateTime(2026, 10, 15));

            string semester = SemesterResolver.GetCurrentSemester(clock);

            Assert.Equal("autumn_winter", semester);
        }

        [Fact]
        public void exam_ticket_is_deterministic_with_fake_random()
        {
            var picker = new FakeRandomPicker(7);

            int firstTicket = ExamTicketSelector.PickTicket(picker, 25);
            int secondTicket = ExamTicketSelector.PickTicket(picker, 25);

            Assert.Equal(7, firstTicket);
            Assert.Equal(firstTicket, secondTicket);
            Assert.InRange(firstTicket, 1, 25);
        }

        [Fact]
        public void group_storage_fake_keeps_added_students()
        {
            var storage = new FakeGroupStorage();
            var student = new BudgetStudent("0193479", "Ivanov Ivan", 2, new[] { 4, 5 }, new AcademicScholarship());

            storage.Add(student);
            IReadOnlyList<Student> students = storage.GetAll();

            Assert.Single(students);
            Assert.Equal("0193479", students[0].GetId());
        }
    }
}