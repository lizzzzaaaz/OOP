using System;
using System.Collections.Generic;

namespace Lab2_OOP
{
    public class GroupCurriculumTemplate
    {
        public string GroupName { get; set; }
        public string DirectionName { get; set; }
        public int EnrollmentYear { get; set; }
        public int SemestersCount { get; set; }
        public List<string> Disciplines { get; set; }

        public GroupCurriculumTemplate(
            string groupName,
            string directionName,
            int enrollmentYear,
            int semestersCount,
            IEnumerable<string>? disciplines = null)
        {
            if (string.IsNullOrWhiteSpace(groupName))
            {
                throw new ArgumentException("Название/шифр группы не может быть пустым!");
            }

            if (string.IsNullOrWhiteSpace(directionName))
            {
                throw new ArgumentException("Направление подготовки не может быть пустым!");
            }

            GroupName = groupName;
            DirectionName = directionName;
            EnrollmentYear = enrollmentYear;
            SemestersCount = semestersCount;
            Disciplines = disciplines != null ? new List<string>(disciplines) : new List<string>();
        }

        // Поля GroupName, DirectionName и SemestersCount — примитивы/строки (при переприсваивании не мутируют образец),
        // а Disciplines — изменяемый список, поэтому копируем его глубоко (создаём новый List<string>).
        public GroupCurriculumTemplate CloneWithEnrollmentYear(int newEnrollmentYear)
        {
            return new GroupCurriculumTemplate(
                GroupName,
                DirectionName,
                newEnrollmentYear,
                SemestersCount,
                new List<string>(Disciplines));
        }
    }
}