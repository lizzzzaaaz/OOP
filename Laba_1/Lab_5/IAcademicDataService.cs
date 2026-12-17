using System.Collections.Generic;

namespace Lab2_OOP
{
    public interface IAcademicDataService
    {
        IReadOnlyList<int> GetStudentGrades(string studentId);
        IReadOnlyList<string> GetSemesterDisciplines(int semester);
    }
}