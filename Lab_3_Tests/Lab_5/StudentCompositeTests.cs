using Xunit;

namespace Lab2_OOP.Tests
{
    public class StudentCompositeTests
    {
        [Fact]
        public void FacultyDepartmentGroupStudent_TraversesAllStudentsForAverageAndCount()
        {
            var factory = new StudentFactory();
            var st1 = factory.CreateBudgetStudent("01", "Иванов Иван", 2, new[] { 5, 5 });      // ср. 5.0
            var st2 = factory.CreateBudgetStudent("02", "Петров Пётр", 2, new[] { 4, 4 });      // ср. 4.0
            var st3 = factory.CreateContractStudent("03", "Сидоров Семён", 1, new[] { 3, 3 });  // ср. 3.0

            IStudentComponent leaf1 = new StudentLeaf(st1);
            Assert.Equal(1, leaf1.GetStudentCount());
            Assert.Equal(5.0, leaf1.GetAverageGrade());

            var group1 = new StudentCompositeNode("Группа 1");
            group1.Add(leaf1);
            group1.Add(new StudentLeaf(st2)); // в группе 1: 5.0 и 4.0 -> ср. 4.5, студентов 2

            var group2 = new StudentCompositeNode("Группа 2");
            group2.Add(new StudentLeaf(st3)); // в группе 2: 3.0 -> ср. 3.0, студент 1

            var department = new StudentCompositeNode("Кафедра прикладной математики");
            department.Add(group1);
            department.Add(group2);

            var faculty = new StudentCompositeNode("Факультет");
            faculty.Add(department);

            Assert.Equal(2, group1.GetStudentCount());
            Assert.Equal(4.5, group1.GetAverageGrade());

            Assert.Equal(1, group2.GetStudentCount());
            Assert.Equal(3.0, group2.GetAverageGrade());

            // По всем 3 студентам: (5.0 + 4.0 + 3.0) / 3 = 4.0
            // (а не (4.5 + 3.0) / 2 = 3.75)
            Assert.Equal(3, department.GetStudentCount());
            Assert.Equal(4.0, department.GetAverageGrade());

            Assert.Equal(3, faculty.GetStudentCount());
            Assert.Equal(4.0, faculty.GetAverageGrade());
        }

        [Fact]
        public void EmptyNode_ReturnsZeroCountAndZeroAverage()
        {
            var emptyDepartment = new StudentCompositeNode("Пустая кафедра");

            Assert.Equal(0, emptyDepartment.GetStudentCount());
            Assert.Equal(0.0, emptyDepartment.GetAverageGrade());
        }
    }
}