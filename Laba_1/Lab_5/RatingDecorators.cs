using System;
using System.Collections.Generic;
using System.Globalization;

namespace Lab2_OOP
{
    public interface IRatingService
    {
        double GetRating(Student student);
    }

    public sealed class BaseRatingService : IRatingService
    {
        public double GetRating(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            return student.GetRating();
        }
    }

    public sealed class RetryingRatingServiceDecorator : IRatingService
    {
        private readonly IRatingService _inner;
        private readonly int _maxRetries;

        public RetryingRatingServiceDecorator(IRatingService inner, int maxRetries = 2)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            if (maxRetries < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxRetries));
            }

            _maxRetries = maxRetries;
        }

        public double GetRating(Student student)
        {
            int attemptsLeft = _maxRetries;
            while (true)
            {
                try
                {
                    return _inner.GetRating(student);
                }
                catch (InvalidOperationException) when (attemptsLeft > 0)
                {
                    attemptsLeft--;
                }
            }
        }
    }

    public sealed class CachingRatingServiceDecorator : IRatingService
    {
        private readonly IRatingService _inner;
        private readonly Dictionary<string, double> _cache = new();

        public CachingRatingServiceDecorator(IRatingService inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public double GetRating(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            string id = student.GetId();
            if (_cache.TryGetValue(id, out double cachedRating))
            {
                return cachedRating;
            }

            double rating = _inner.GetRating(student);
            _cache[id] = rating;
            return rating;
        }
    }

    public sealed class LoggingRatingServiceDecorator : IRatingService
    {
        private readonly IRatingService _inner;
        private readonly List<string> _logs;

        public LoggingRatingServiceDecorator(IRatingService inner, List<string>? logs = null)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _logs = logs ?? new List<string>();
        }

        public IReadOnlyList<string> Logs => _logs;

        public double GetRating(Student student)
        {
            double rating = _inner.GetRating(student);
            string id = student?.GetId() ?? "<null>";
            _logs.Add(string.Format(
                CultureInfo.InvariantCulture,
                "Пересчитан рейтинг студента {0}: {1:F2}",
                id,
                rating));
            return rating;
        }
    }
}