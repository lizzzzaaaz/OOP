using System;
using Lab2_OOP;
using NSubstitute;
using Xunit;

namespace Lab_3_Tests
{
    public class DeaneryXmlStudentAdapterTests
    {
        [Fact]
        public void GetStudents_ConvertsOutOfOrderXmlRomanCourseAndFormCode()
        {
            string xml = @"
<deaneryExport>
    <student>
        <grades>5, 4, 5</grades>
        <educationFormCode>1</educationFormCode>
        <id>7001</id>
        <courseRoman>III</courseRoman>
        <fullName>Иванова Анна Сергеевна</fullName>
    </student>
    <student>
        <fullName>Петров Олег Иванович</fullName>
        <courseRoman>II</courseRoman>
        <educationFormCode>4</educationFormCode>
        <workingYearsRequired>3</workingYearsRequired>
        <enterpriseName>ООО «ПромГазСервис»</enterpriseName>
        <grades>4, 4, 5</grades>
        <id>7002</id>
    </student>
</deaneryExport>";

            IDeaneryXmlSource stubSource = Substitute.For<IDeaneryXmlSource>();
            stubSource.ExportStudentsXml().Returns(xml);

            var adapter = new DeaneryXmlStudentAdapter(stubSource);
            var students = adapter.GetStudents();

            Assert.Equal(2, students.Count);

            Assert.IsType<BudgetStudent>(students[0]);
            Assert.Equal("7001", students[0].GetId());
            Assert.Equal("Иванова Анна Сергеевна", students[0].GetFullName());
            Assert.Equal(3, students[0].GetCourse());
            Assert.Equal("Бюджет", students[0].GetEducationForm().GetName());

            var targetStudent = Assert.IsType<TargetStudent>(students[1]);
            Assert.Equal("7002", targetStudent.GetId());
            Assert.Equal(2, targetStudent.GetCourse());
            Assert.Equal("ООО «ПромГазСервис»", targetStudent.GetEnterpriseName());
            Assert.Equal(3, targetStudent.GetWorkingYearsRequired());
        }

        [Fact]
        public void GetStudents_InvalidRomanCourseOrFormCode_ThrowsFormatException()
        {
            string badXml = @"
<deaneryExport>
    <student>
        <id>7003</id>
        <fullName>Смирнов Кирилл</fullName>
        <courseRoman>IX</courseRoman>
        <educationFormCode>99</educationFormCode>
        <grades>4, 3</grades>
    </student>
</deaneryExport>";

            IDeaneryXmlSource stubSource = Substitute.For<IDeaneryXmlSource>();
            stubSource.ExportStudentsXml().Returns(badXml);

            var adapter = new DeaneryXmlStudentAdapter(stubSource);

            Assert.Throws<FormatException>(() => adapter.GetStudents());
        }
    }
}