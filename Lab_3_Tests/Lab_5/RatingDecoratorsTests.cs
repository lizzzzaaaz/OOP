using System;
using System.Collections.Generic;
using Xunit;

namespace Lab2_OOP.Tests
{
    public class RatingDecoratorsTests
    {
        private sealed class FlakyRatingService : IRatingService
        {
            private readonly IRatingService _inner;
            private readonly int _failuresToThrow;
            private int _calls;

            public FlakyRatingService(IRatingService inner, int failuresToThrow)
            {
                _inner = inner;
                _failuresToThrow = failuresToThrow;
            }

            public int Calls => _calls;

            public double GetRating(Student student)
            {
                _calls++;
                if (_calls <= _failuresToThrow)
                {
                    throw new InvalidOperationException("База данных временно недоступна");
                }

                return _inner.GetRating(student);
            }
        }

        private static Student CreateSampleStudent()
        {
            var factory = new StudentFactory();
            return factory.CreateBudgetStudent(
                "0193479",
                "Иванов Иван Иванович",
                2,
                new[] { 5, 4, 5, 4 });
        }

        [Fact]
        public void LogBeforeCache_LogsEveryCallEvenWhenServedFromCache()
        {
            var student = CreateSampleStudent();
            var flaky = new FlakyRatingService(new BaseRatingService(), failuresToThrow: 1);
            var logs = new List<string>();

            IRatingService pipeline =
                new LoggingRatingServiceDecorator(
                    new CachingRatingServiceDecorator(
                        new RetryingRatingServiceDecorator(flaky, maxRetries: 2)),
                    logs);

            double first = pipeline.GetRating(student);
            double second = pipeline.GetRating(student);

            Assert.Equal(first, second);
            Assert.Equal(2, logs.Count);
            Assert.Equal(2, flaky.Calls);
        }

        [Fact]
        public void CacheBeforeLog_LogsOnlyOnCacheMiss()
        {
            var student = CreateSampleStudent();
            var flaky = new FlakyRatingService(new BaseRatingService(), failuresToThrow: 1);
            var logs = new List<string>();

            var logging = new LoggingRatingServiceDecorator(
                new RetryingRatingServiceDecorator(flaky, maxRetries: 2),
                logs);

            IRatingService pipeline = new CachingRatingServiceDecorator(logging);

            double first = pipeline.GetRating(student);
            double second = pipeline.GetRating(student);

            Assert.Equal(first, second);
            Assert.Single(logs);
            Assert.Equal(2, flaky.Calls);
        }
    }
}