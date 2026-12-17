using System;
using Xunit;

namespace Lab2_OOP.Tests
{
    public class StudentEnrollmentFacadeTests
    {
        private static StudentEnrollmentFacade CreateFacade()
        {
            return new StudentEnrollmentFacade(
                new DocumentVerificationService(),
                new StudentRecordService(new StudentFactory()),
                new GroupAssignmentService(),
                new RecordBookService());
        }

        [Fact]
        public void Enroll_ValidDocuments_CreatesStudentAssignsGroupAndIssuesRecordBook()
        {
            var facade = CreateFacade();

            var result = facade.Enroll(
                studentId: "101",
                fullName: "Смирнова Анна",
                course: 1,
                isBudget: true,
                grades: new[] { 5, 4, 5 },
                documents: new[] { "Passport", "HighSchoolDiploma" },
                preferredGroup: "ПМ-101");

            Assert.NotNull(result.Student);
            Assert.Equal("101", result.Student.GetId());
            Assert.Equal("Смирнова Анна", result.Student.GetFullName());
            Assert.Equal("ПМ-101", result.GroupName);
            Assert.Equal("ЗК-101-ПМ-101", result.RecordBookNumber);
        }

        [Fact]
        public void Enroll_MissingRequiredDocument_ThrowsBeforeCreatingRecord()
        {
            var facade = CreateFacade();

            Assert.Throws<InvalidOperationException>(() =>
                facade.Enroll(
                    studentId: "102",
                    fullName: "Козлов Дмитрий",
                    course: 1,
                    isBudget: false,
                    grades: new[] { 4, 4 },
                    documents: new[] { "Passport" }));
        }
    }
}