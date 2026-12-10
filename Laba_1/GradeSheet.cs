using System.Collections.Generic;

namespace Lab2_OOP
{
    public class GradeSheet
    {
        public string SubjectName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public List<int> Grades { get; } = new List<int>();

        public void Reset()
        {
            SubjectName = string.Empty;
            GroupName = string.Empty;
            Grades.Clear();
        }
    }
}