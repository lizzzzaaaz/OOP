using System;

namespace Lab2_OOP
{
    public interface IScholarshipThresholds
    {
        double MinAcademicAverage { get; }
        double MinEnhancedAverage { get; }
    }

    public sealed class ScholarshipThresholds : IScholarshipThresholds
    {
        public double MinAcademicAverage { get; }
        public double MinEnhancedAverage { get; }

        public ScholarshipThresholds(double minAcademicAverage = 4.0, double minEnhancedAverage = 5.0)
        {
            if (minAcademicAverage < 2.0 || minAcademicAverage > 5.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minAcademicAverage),
                    "Порог обычной стипендии должен быть в диапазоне от 2.0 до 5.0.");
            }

            if (minEnhancedAverage < minAcademicAverage || minEnhancedAverage > 5.0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(minEnhancedAverage),
                    "Порог повышенной стипендии не может быть меньше порога обычной и больше 5.0.");
            }

            MinAcademicAverage = minAcademicAverage;
            MinEnhancedAverage = minEnhancedAverage;
        }
    }

    public sealed class ScholarshipEvaluator
    {
        private readonly IScholarshipThresholds _thresholds;

        public ScholarshipEvaluator(IScholarshipThresholds thresholds)
        {
            _thresholds = thresholds ?? throw new ArgumentNullException(nameof(thresholds));
        }

        public string EvaluateLevel(double averageGrade)
        {
            if (averageGrade >= _thresholds.MinEnhancedAverage)
            {
                return "enhanced";
            }

            if (averageGrade >= _thresholds.MinAcademicAverage)
            {
                return "academic";
            }

            return "none";
        }
    }
}