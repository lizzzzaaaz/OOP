using System;
using System.Diagnostics;

namespace Lab2_OOP
{
    public readonly record struct PoolBenchmarkResult(
        TimeSpan WithoutPoolElapsed,
        TimeSpan WithPoolElapsed);

    public static class GradeSheetPoolBenchmark
    {
        public static PoolBenchmarkResult Run1000SheetsBenchmark()
        {
            const int iterations = 1000;

            // 1. Без пула: на каждую ведомость создаётся новый объект
            var swWithoutPool = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                var sheet = new GradeSheet
                {
                    SubjectName = "ООП",
                    GroupName = "ИС-21"
                };
                sheet.Grades.Add(5);
                sheet.Grades.Add(4);
            }
            swWithoutPool.Stop();

            // 2. С пулом: берём из пула, заполняем, очищаем и возвращаем обратно
            var pool = new GradeSheetPool(initialCapacity: 10);
            var swWithPool = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                var sheet = pool.Acquire();
                sheet.SubjectName = "ООП";
                sheet.GroupName = "ИС-21";
                sheet.Grades.Add(5);
                sheet.Grades.Add(4);

                pool.Release(sheet);
            }
            swWithPool.Stop();

            return new PoolBenchmarkResult(swWithoutPool.Elapsed, swWithPool.Elapsed);
        }
    }
}