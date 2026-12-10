using Lab2_OOP;
using Xunit;

namespace Lab_3_Tests
{
    public class GradeSheetPoolTests
    {
        [Fact]
        public void AcquireAndRelease_ResetsStateAndReusesInstance()
        {
            var pool = new GradeSheetPool();

            var first = pool.Acquire();
            first.SubjectName = "Базы данных";
            first.GroupName = "ИС-21";
            first.Grades.Add(5);

            pool.Release(first);
            var second = pool.Acquire();

            Assert.Same(first, second);
            Assert.Equal(string.Empty, second.SubjectName);
            Assert.Equal(string.Empty, second.GroupName);
            Assert.Empty(second.Grades);
        }

        [Fact]
        public void Run1000SheetsBenchmark_CompletesAndReturnsPositiveDurations()
        {
            var result = GradeSheetPoolBenchmark.Run1000SheetsBenchmark();

            Assert.True(result.WithoutPoolElapsed >= System.TimeSpan.Zero);
            Assert.True(result.WithPoolElapsed >= System.TimeSpan.Zero);
        }
    }
}