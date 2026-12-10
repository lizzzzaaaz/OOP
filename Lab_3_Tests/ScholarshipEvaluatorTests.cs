using NSubstitute;
using Xunit;
using Lab2_OOP;

namespace Lab_3_Tests
{
    public class ScholarshipEvaluatorTests
    {
        [Fact]
        public void evaluator_uses_injected_thresholds_substitute()
        {
            IScholarshipThresholds thresholdsSubstitute = Substitute.For<IScholarshipThresholds>();
            thresholdsSubstitute.MinAcademicAverage.Returns(4.2);
            thresholdsSubstitute.MinEnhancedAverage.Returns(4.8);

            var evaluator = new ScholarshipEvaluator(thresholdsSubstitute);

            string result = evaluator.EvaluateLevel(4.5);

            Assert.Equal("academic", result);
        }

        [Fact]
        public void evaluator_evaluates_thresholds_correctly()
        {
            IScholarshipThresholds thresholds = new ScholarshipThresholds(4.0, 5.0);
            var evaluator = new ScholarshipEvaluator(thresholds);

            Assert.Equal("enhanced", evaluator.EvaluateLevel(5.0));
            Assert.Equal("academic", evaluator.EvaluateLevel(4.5));
            Assert.Equal("none", evaluator.EvaluateLevel(3.5));
        }
    }
}