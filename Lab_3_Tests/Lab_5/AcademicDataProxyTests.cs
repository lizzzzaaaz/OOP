using System;
using System.Collections.Generic;
using Xunit;

namespace Lab2_OOP.Tests
{
    public sealed class AcademicDataProxyTests
    {
        private sealed class FakeRealAcademicDataService : IAcademicDataService
        {
            public int GradesCallCount { get; private set; }
            public int DisciplinesCallCount { get; private set; }

            public IReadOnlyList<int> GetStudentGrades(string studentId)
            {
                GradesCallCount++;
                return new List<int> { 5, 4, 5 };
            }

            public IReadOnlyList<string> GetSemesterDisciplines(int semester)
            {
                DisciplinesCallCount++;
                return new List<string> { $"Дисциплина {semester}A", $"Дисциплина {semester}B" };
            }
        }

        [Fact]
        public void CreatingProxy_DoesNotLoadDataImmediately()
        {
            var fakeReal = new FakeRealAcademicDataService();
            _ = new AcademicDataProxy(fakeReal);

            Assert.Equal(0, fakeReal.GradesCallCount);
            Assert.Equal(0, fakeReal.DisciplinesCallCount);
        }

        [Fact]
        public void GetStudentGrades_LoadsOnceAndCachesForSameStudent()
        {
            var fakeReal = new FakeRealAcademicDataService();
            var proxy = new AcademicDataProxy(fakeReal);

            var firstCall = proxy.GetStudentGrades("ST-01");
            var secondCall = proxy.GetStudentGrades("ST-01");

            Assert.Equal(1, fakeReal.GradesCallCount);
            Assert.Same(firstCall, secondCall);
        }

        [Fact]
        public void GetSemesterDisciplines_LoadsOnceAndCachesPerSemester()
        {
            var fakeReal = new FakeRealAcademicDataService();
            var proxy = new AcademicDataProxy(fakeReal);

            var sem1First = proxy.GetSemesterDisciplines(2);
            var sem1Second = proxy.GetSemesterDisciplines(2);
            var sem2First = proxy.GetSemesterDisciplines(3);

            Assert.Equal(2, fakeReal.DisciplinesCallCount);
            Assert.Same(sem1First, sem1Second);
            Assert.NotSame(sem1First, sem2First);
        }

        [Fact]
        public void GetStudentGrades_ThrowsWhenStudentIdIsEmpty()
        {
            var fakeReal = new FakeRealAcademicDataService();
            var proxy = new AcademicDataProxy(fakeReal);

            Assert.Throws<ArgumentException>(() => proxy.GetStudentGrades("   "));
        }

        [Fact]
        public void GetSemesterDisciplines_ThrowsWhenSemesterIsNotPositive()
        {
            var fakeReal = new FakeRealAcademicDataService();
            var proxy = new AcademicDataProxy(fakeReal);

            Assert.Throws<ArgumentOutOfRangeException>(() => proxy.GetSemesterDisciplines(0));
        }
    }
}