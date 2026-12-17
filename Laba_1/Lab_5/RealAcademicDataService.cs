using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public sealed class RealAcademicDataService : IAcademicDataService
    {
        public IReadOnlyList<int> GetStudentGrades(string studentId)
        {
            if (string.IsNullOrWhiteSpace(studentId))
                throw new ArgumentException("Не указан ID студента.", nameof(studentId));

            Console.WriteLine($"[RealService] Загружаем историю оценок для студента {studentId}...");
            return new List<int> { 5, 4, 5, 4 };
        }

        public IReadOnlyList<string> GetSemesterDisciplines(int semester)
        {
            if (semester <= 0)
                throw new ArgumentOutOfRangeException(nameof(semester), "Номер семестра должен быть положительным.");

            Console.WriteLine($"[RealService] Загружаем список дисциплин для семестра {semester}...");
            return semester switch
            {
                1 => new List<string> { "Математический анализ", "Основы программирования", "Линейная алгебра" },
                2 => new List<string> { "ООП на C#", "Дискретная математика", "Базы данных" },
                3 => new List<string> { "Алгоритмы и структуры данных", "Теория вероятностей", "Архитектура ЭВМ" },
                _ => new List<string> { $"Дисциплина {semester}.1", $"Дисциплина {semester}.2" }
            };
        }
    }
}