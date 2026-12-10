using Lab2_OOP;
using Xunit;

namespace Lab_3_Tests
{
    public class GroupCurriculumTemplateTests
    {
        [Fact]
        public void CloneWithEnrollmentYear_ModifiesOnlyYear_KeepsPrototypeIndependent()
        {
            var prototype = new GroupCurriculumTemplate(
                "ИС",
                "Информатика и вычислительная техника",
                2025,
                8,
                new[] { "ООП", "Базы данных" });

            var copy = prototype.CloneWithEnrollmentYear(2026);
            copy.Disciplines.Add("Машинное обучение");
            copy.GroupName = "ИС-26";

            Assert.Equal(2025, prototype.EnrollmentYear);
            Assert.Equal(2026, copy.EnrollmentYear);

            Assert.Equal("ИС", prototype.GroupName);
            Assert.Equal("ИС-26", copy.GroupName);

            Assert.Equal(2, prototype.Disciplines.Count);
            Assert.DoesNotContain("Машинное обучение", prototype.Disciplines);
            Assert.Equal(3, copy.Disciplines.Count);
        }
    }
}