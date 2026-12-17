using System.Collections.Generic;

namespace Lab2_OOP
{

    public interface IStudentSource
    {
        IReadOnlyList<Student> GetStudents();
    }
}