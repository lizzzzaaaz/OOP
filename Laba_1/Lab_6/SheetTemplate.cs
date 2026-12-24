namespace Lab2_OOP
{
    public abstract class SheetTemplate
    {
        public string Build(string subject, Dictionary<Student, int> grades)
        {
            List<string> lines = new List<string>();
            lines.Add(Header(subject));
            foreach (KeyValuePair<Student, int> pair in grades)
            {
                lines.Add(Row(pair.Key, pair.Value));
            }

            lines.Add(Total(grades));
            return string.Join(Environment.NewLine, lines);
        }

        protected abstract string Header(string subject);
        protected abstract string Row(Student student, int grade);

        protected virtual string Total(Dictionary<Student, int> grades)
        {
            int passed = 0;
            foreach (int grade in grades.Values)
            {
                if (grade >= 3)
                {
                    passed++;
                }
            }

            return $"Сдали: {passed} из {grades.Count}";
        }
    }

    public class ExamSheet : SheetTemplate
    {
        protected override string Header(string subject)
        {
            return $"Экзамен: {subject}";
        }
        protected override string Row(Student student, int grade)
        {
            return $"{student.GetFullName()} — {grade}";
        }

        protected override string Total(Dictionary<Student, int> grades)
        {
            string result = base.Total(grades);
            if (grades.Count == 0)
            {
                return result;
            }

            double average = grades.Values.Average();
            return $"{result}, средний балл: {average:F2}";
        }
    }

    public class CreditSheet : SheetTemplate
    {
        protected override string Header(string subject)
        {
            return $"Зачёт: {subject}";
        }

        protected override string Row(Student student, int grade)
        {
            string result;
            if (grade >= 3)
            {
                result = "зачтено";
            }
            else
            {
                result = "не зачтено";
            }

            return $"{student.GetFullName()} — {result}";
        }
    }
}
