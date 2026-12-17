using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public sealed class AcademicDataProxy : IAcademicDataService
    {
        private readonly IAcademicDataService _realService;
        private readonly Dictionary<string, IReadOnlyList<int>> _gradesCache = new();
        private readonly Dictionary<int, IReadOnlyList<string>> _disciplinesCache = new();

        public AcademicDataProxy(IAcademicDataService realService)
        {
            _realService = realService ?? throw new ArgumentNullException(nameof(realService));
        }

        public IReadOnlyList<int> GetStudentGrades(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Не указан ID студента.", nameof(studentId));

            if (!_gradesCache.TryGetValue(studentId, out var grades))
            {
                grades = _realService.GetStudentGrades(studentId);
                _gradesCache[studentId] = grades;
            }

            return grades;
        }

        public IReadOnlyList<string> GetSemesterDisciplines(int semester)
        {
            if (semester <= 0)
                throw new ArgumentOutOfRangeException(nameof(semester), "Номер семестра должен быть положительным.");

            if (!_disciplinesCache.TryGetValue(semester, out var disciplines))
            {
                disciplines = _realService.GetSemesterDisciplines(semester);
                _disciplinesCache[semester] = disciplines;
            }

            return disciplines;
        }
    }
}